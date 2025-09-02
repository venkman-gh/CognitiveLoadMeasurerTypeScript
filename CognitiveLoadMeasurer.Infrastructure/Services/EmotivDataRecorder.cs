using CognitiveloadMeasurer.UseCases.Helpers;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CortexAccess;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.Text;

namespace CognitiveLoadMeasurer.Infrastructure.Services;

public class EmotivDataRecorder : IEmotivDataRecorder
{
    private Dictionary<string, FileStream> _fileStreams = new();
    private IEmotivStreamManager _streamManager;
    private readonly ICortexLogger cortexLogger;

    public bool IsRecording { get; private set; }
    public IReadOnlyList<string> ActiveStreams => _streams.AsReadOnly();
    private List<string> _streams = new();
    private bool _isStopping = false;
    private TimestampFormat timeStampFormat;
    private readonly Dictionary<string, List<string>> _cachedHeaders = new();
    private readonly HashSet<string> _writtenHeaderStreams = new();
    private int _dataReceivedInvocationCount = 0;
    private DateTime _dataReceivedLastReset = DateTime.UtcNow;
    private readonly EmotivTimestampFormatter _timestampFormatter = new();


    public EmotivDataRecorder(IEmotivStreamManager streamManager, ICortexLogger cortexLogger)
    {
        _streamManager = streamManager;
        this.cortexLogger=cortexLogger;
    }

    // This method expects a session already to be present. Setting up a session  can take up a few seconds and therefore cannot be done during the recording
    public async Task<bool> StartRecordingAsync(string folderPath, string recordingName, IEnumerable<string> streams, TimestampFormat timestampFormat = TimestampFormat.Iso8601)
    {
        cortexLogger.LogInfo($"🛠 Using timestamp format: {timestampFormat}");

        if (IsRecording)
            return false;

        if (!_streamManager.IsSessionActive)
        {
            cortexLogger.LogError("❌ Cannot start recording: Emotiv session is not active.");
            return false;
        }

        timeStampFormat = timestampFormat;
        _timestampFormatter.StartRecording();
        _streams = streams.Distinct().ToList();

        foreach (var stream in _streams)
        {
            var path = EmotivFilePathHelper.GetFilePath(folderPath, recordingName, stream);

            if (File.Exists(path))
                File.Delete(path);

            _fileStreams[stream] = new FileStream(path, FileMode.Create, FileAccess.Write);
        }

        //_streamManager.OnStreamSubscribed += HandleStreamSubscribed;
        //_streamManager.OnDataReceived += HandleDataReceived;

        cortexLogger.LogInfo("✅ Emotiv recording started.");
        IsRecording = true;

        return true;
    }

    public void Reset()
    {
        _fileStreams.Clear();
        _writtenHeaderStreams.Clear();
        IsRecording = false;
        _isStopping = false;
    }


    public async Task StopRecordingAsync()
    {

        if (!IsRecording) return;

        _isStopping = true;

        await _streamManager.StopSessionAsync();

        foreach (var stream in _fileStreams.Values)
            stream.Dispose();

        _fileStreams.Clear();
        IsRecording = false;
        _isStopping = false;

        // 🔌 Unsubscribe from stream events to avoid memory leaks and duplicates
        // This complements the WireUpToStreamEvents call done before the session starts
        UnwireFromStreamEvents(_streamManager);

        cortexLogger.LogInfo("🛑 Emotiv Recording stopped.");
    }



    private void HandleStreamSubscribed(object sender, Dictionary<string, JArray> headers)
    {
        cortexLogger.LogInfo($"📝 EmotivDataRecorder received headers for: {string.Join(", ", headers.Keys)}");

        foreach (var kv in headers)
        {
            var stream = kv.Key;
            var header = kv.Value.ToObject<List<object>>();
            var list = new List<string> { "Timestamp" };
            list.AddRange(header.Select(h => h.ToString()));

            _cachedHeaders[stream] = list;
            cortexLogger.LogInfo($"📥 Cached header for stream '{stream}': {string.Join(",", list)}");
        }
    }


    private void HandleDataReceived(object sender, EmotivStreamData e)
    {
        if (_isStopping || !IsRecording)
        {
            cortexLogger.LogError($"⚠️ Emotiv data received for {e.StreamName} but recorder is not active.");
            return;
        }

        if (!_fileStreams.ContainsKey(e.StreamName))
        {
            cortexLogger.LogError($"⚠️ Emotiv data received for {e.StreamName} but no file stream is registered.");
            return;
        }

        // Track how often this is called in a short time
        _dataReceivedInvocationCount++;

        if ((DateTime.UtcNow - _dataReceivedLastReset).TotalSeconds > 1)
        {
            _dataReceivedInvocationCount = 1;
            _dataReceivedLastReset = DateTime.UtcNow;
        }
        else if (_dataReceivedInvocationCount > 10) // More than 10 events in 1s? Probably double-subscription
        {
            cortexLogger.LogError("⚠️ HandleDataReceived invoked unusually often — possible duplicate subscription?");
        }

        // ✅ Write header once before the first row
        if (!_writtenHeaderStreams.Contains(e.StreamName) && _cachedHeaders.TryGetValue(e.StreamName, out var header))
        {
            WriteLine(e.StreamName, header);
            _writtenHeaderStreams.Add(e.StreamName);
            _cachedHeaders.Remove(e.StreamName);
            cortexLogger.LogInfo($"✅ Header written for stream '{e.StreamName}' on first data received.");
            cortexLogger.LogInfo($"✅ Header written and removed for stream '{e.StreamName}'.");
        }

        // ✅ Format timestamp using unified formatter
        string timestampStr = _timestampFormatter.Format(e.Timestamp, timeStampFormat);

        // Optional: helpful debug log
        cortexLogger.LogInfo(
            $"⏱ Raw e.Time: {e.Timestamp:O} | Formatted: {timestampStr} | Format type: {timeStampFormat}");

        // ✅ Write data row
        var data = new List<string> { timestampStr };
        data.AddRange(e.Values.Select(v =>
            v is IFormattable f
                ? f.ToString(null, CultureInfo.InvariantCulture)
                : v?.ToString() ?? ""));

        cortexLogger.LogInfo($"🧠 Writing data row for stream '{e.StreamName}' at timestamp {timestampStr}");
        WriteLine(e.StreamName, data);
    }





    private void WriteLine(string stream, List<string> values)
    {
        if (!_fileStreams.TryGetValue(stream, out var streamFile)) return;

        var line = string.Join(",", values) + Environment.NewLine;
        var bytes = Encoding.UTF8.GetBytes(line);
        streamFile.Write(bytes, 0, bytes.Length);
    }

    // This method wires the recorder to stream events early — before the session actually starts.
    // This is important because events like OnStreamSubscribed (which delivers the header)
    // can fire immediately during session creation. If we wait too long, we miss them.
    public void WireUpToStreamEvents(IEmotivStreamManager manager)
    {
        manager.OnDataReceived += HandleDataReceived;
        manager.OnStreamSubscribed += HandleStreamSubscribed;
    }

    // Optional: Call this when you want to stop listening to avoid memory leaks.
    public void UnwireFromStreamEvents(IEmotivStreamManager manager)
    {
        manager.OnDataReceived -= HandleDataReceived;
        manager.OnStreamSubscribed -= HandleStreamSubscribed;
    }

}