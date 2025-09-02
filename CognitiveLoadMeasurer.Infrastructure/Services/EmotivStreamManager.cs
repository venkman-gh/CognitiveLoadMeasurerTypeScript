using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.Infrastructure.Services.Interfaces;
using CortexAccess;
using Newtonsoft.Json.Linq;
using System.Collections;

namespace CognitiveLoadMeasurer.Infrastructure.Services;

public class EmotivStreamManager: IEmotivStreamManager
{
    private readonly CortexClient _ctxClient;
    private readonly IEmotivConnector _connector;
    private readonly ICortexLogger cortexLogger;
    private string _sessionId = "";
    private bool _sessionAlreadyCreated = false;
    public bool IsSessionActive => !string.IsNullOrEmpty(_sessionId);

    private List<string> _activeStreams = new();
    private TaskCompletionSource<bool> _readyTcs = new();

    public event EventHandler<EmotivStreamData> OnDataReceived;
    public event EventHandler<Dictionary<string, JArray>> OnStreamSubscribed;

    /// <summary>
    /// This class is responsible for all the logic around subscribing to Emotiv streams. The basic flow is as follows:
    ///
    /// 1. A session is established by calling StartSessionAsync() on the EmotivStreamManager.
    ///    This triggers `_ctxClient.CreateSession()` which eventually invokes `OnCreateSession`.
    ///    `OnCreateSession` raises the `OnSessionCreated` event in EmotivStreamManager,
    ///    which immediately subscribes to the required data streams via Cortex (`SubscribeToStreams(...)`).
    ///
    /// 2. As soon as the Cortex SDK confirms a subscription, it raises `OnStreamSubscribed`,
    ///    which passes the headers for each subscribed stream. At this point, the recording has **not yet started**.
    ///
    ///    👉 Because of this, headers must be **temporarily cached** in memory until the actual recording begins.
    ///    This is handled in `EmotivDataRecorder.HandleStreamSubscribed`, which stores headers in `_cachedHeaders`.
    ///
    /// 3. Recording officially begins when `EmotivDataRecorder.StartRecordingAsync(...)` is called.
    ///    This method:
    ///    - Creates the output file streams
    ///    - Registers `OnStreamSubscribed` and `OnDataReceived` event handlers
    ///
    ///    💡 **Important detail**: although `OnDataReceived += HandleDataReceived` is called *during* StartRecordingAsync,
    ///    **the Cortex SDK continues sending data indefinitely once subscribed.**
    ///
    ///    This means:
    ///    - Even if `OnDataReceived` wasn’t hooked up when the session was created, data will still arrive
    ///    - Once `HandleDataReceived` is attached, it will start receiving that stream of data (it wasn’t missed; it was just unobserved)
    ///
    /// 4. When data begins arriving in `HandleDataReceived`, the recorder:
    ///    - Writes the cached header for that stream (only once)
    ///    - Then writes each new data row with the selected timestamp format
    ///
    ///    ✅ Because the stream subscription happened *before* recording, and data is being sent continuously,
    ///    it’s safe to register `HandleDataReceived` just-in-time, at the point of recording.
    ///    The key is that **headers arrive early and must be cached**, but **data arrives continuously**, so we don’t miss it.

    /// IMPORTANT: The order of construction and event wiring is critical to ensure correct handling of Emotiv Cortex stream events.
    ///
    /// 🔁 WHY THIS MATTERS:
    /// The Cortex API (via WebSocket) immediately starts sending metadata (like stream headers) as soon as a session is created
    /// and streams are subscribed. These headers are sent only once (via the OnStreamSubscribed event),
    /// and must be captured immediately — otherwise they are lost.
    ///
    /// 💡 HOW THIS WORKS:
    /// 1. EmotivDataRecorder is registered as a singleton and constructed BEFORE any session is started.
    ///    This ensures it exists and is ready to subscribe to stream events when needed.
    ///
    /// 2. In this use case, we explicitly wire up the recorder to the stream manager **before** calling `StartSessionAsync(...)`.
    ///    This is done by calling:
    ///
    ///        emotivDataRecorder.WireUpToStreamEvents(emotivStreamManager);
    ///
    ///    This attaches the `HandleStreamSubscribed` and `HandleDataReceived` event handlers early,
    ///    so the recorder is ready to capture the one-time headers and begin processing data.
    ///
    /// 3. Only after wiring up the event handlers do we call:
    ///
    ///        await emotivStreamManager.StartSessionAsync(...);
    ///
    ///    This internally creates the session, subscribes to streams, and triggers `OnStreamSubscribed`,
    ///    which sends the headers. Because the recorder is already listening, it successfully caches the headers.
    ///
    /// 🛑 WARNING:
    /// If a future developer changes the order (e.g., starts the session before wiring up the handlers,
    /// or creates EmotivDataRecorder only during `StartRecordingAsync`), then `OnStreamSubscribed`
    /// will fire before the handler is attached — and the recorder will permanently miss the headers.
    /// This will result in incomplete or corrupted CSV output, with no column headers written.
    ///
    /// ✅ BEST PRACTICE:
    /// Always ensure `EmotivDataRecorder` is constructed and event handlers are wired up **before**
    /// any call to `StartSessionAsync` or anything that triggers stream subscription.
    ///
    /// This pattern ensures correct and consistent capture of headers and stream data across all recordings.

    /// </summary>
    /// <param name="connector"></param>
    /// <param name="cortexLogger"></param>

    public EmotivStreamManager(IEmotivConnector connector, ICortexLogger cortexLogger)
    {
        _connector = connector;
        this.cortexLogger=cortexLogger;
        _ctxClient = CortexClient.Instance;
        _ctxClient.OnCreateSession += OnSessionCreated;
        _ctxClient.OnStreamDataReceived += HandleStreamData;
        _ctxClient.OnSubscribeData += HandleStreamSubscribed;

    }

    public async Task<bool> StartSessionAsync(IEnumerable<string> streamKeys)
    {
        if (_sessionAlreadyCreated)
            return true;

        _readyTcs = new TaskCompletionSource<bool>();
        _activeStreams = streamKeys.Distinct().ToList();

        if (!_connector.IsConnected)
        {
            var connected = await _connector.ConnectAsync(string.Empty);
            if (!connected)
            {
                cortexLogger.LogError("❌ Could not connect to Emotiv.");
                return false;
            }
        }

        await EnsureCleanSessionAsync();
        _ctxClient.CreateSession(_connector.CortexToken, _connector.HeadsetId, "open");

        var result = await Task.WhenAny(_readyTcs.Task, Task.Delay(10000));
        if (result != _readyTcs.Task || !_readyTcs.Task.Result)
        {
            cortexLogger.LogError("❌ Emotiv session creation failed.");
            return false;
        }
        _sessionAlreadyCreated = true;
        return true;
    }

    public async Task StopSessionAsync()
    {
        if (!string.IsNullOrEmpty(_sessionId))
        {
            _ctxClient.StopRecord(_connector.CortexToken, _sessionId);
            _ctxClient.UpdateSession(_connector.CortexToken, _sessionId, "close");
            _sessionId = "";
            _sessionAlreadyCreated = false;
            cortexLogger.LogInfo("🛑 Emotiv session closed.");
        }
    }

    private void OnSessionCreated(object? sender, SessionEventArgs args)
    {
        _sessionId = args.SessionId;
        _ctxClient.Subscribe(_connector.CortexToken, _sessionId, _activeStreams);
        _readyTcs.TrySetResult(true);
    }

    private async Task EnsureCleanSessionAsync()
    {
        var sessions = await _ctxClient.QuerySessionsAsync(_connector.CortexToken);
        var toClose = sessions
            .Where(s => s["status"]?.ToString() != "closed")
            .Select(s => s["id"]?.ToString())
            .Where(id => !string.IsNullOrEmpty(id))
            .ToList();

        foreach (var id in toClose)
        {
            _ctxClient.UpdateSession(_connector.CortexToken, id!, "close");
            cortexLogger.LogInfo("🧹 Closed emotiv leftover session: " + id);
        }
    }

    private void HandleStreamSubscribed(object sender, MultipleResultEventArgs e)
    {
        var header = new Dictionary<string, JArray>();
        foreach (JObject item in e.SuccessList)
        {
            var streamName = (string)item["streamName"];
            var cols = (JArray)item["cols"];
            header[streamName] = cols;
        }

        cortexLogger.LogInfo($"📥 OnStreamSubscribed fired for streams: {string.Join(", ", header.Keys)}");

        if (header.Any())
        {
            OnStreamSubscribed?.Invoke(this, header);
            _readyTcs?.TrySetResult(true);
        }
        else
        {
            _readyTcs?.TrySetResult(false);
        }
    }



    private void HandleStreamData(object sender, StreamDataEventArgs e)
    {
        cortexLogger.LogInfo($"📡 Emotiv Raw data received at {DateTime.Now:HH:mm:ss.fff} for stream: {e.StreamName}");

        var data = e.Data.ToObject<ArrayList>().Cast<object>().ToList();
        var eventData = new EmotivStreamData
        {
            StreamName = e.StreamName,
            Timestamp = DateTimeOffset.FromUnixTimeMilliseconds((long)e.Time).UtcDateTime,
            Values = data
        };

        OnDataReceived?.Invoke(this, eventData);
    }

}


