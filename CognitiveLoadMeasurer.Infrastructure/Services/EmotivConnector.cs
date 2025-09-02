// EmotivConnector.cs
using CognitiveLoadMeasurer.Infrastructure.Services.Interfaces;
using CortexAccess;

namespace CognitiveLoadMeasurer.Infrastructure.Services
{
    public class EmotivConnector : IEmotivConnector
    {
        private readonly CortexClient _ctxClient;
        private readonly Authorizer _authorizer;
        private readonly HeadsetFinder _headsetFinder;
        private readonly ICortexLogger cortexLogger;

        public bool IsConnected { get; private set; }
        public string? HeadsetId { get; private set; }
        public string? CortexToken { get; private set; }

        public event EventHandler<string>? HeadsetConnected;
        public event EventHandler<bool>? HeadsetDisconnected;

        public EmotivConnector(ICortexLogger cortexLogger)
        {
            _ctxClient = CortexClient.Instance;
            _authorizer = new Authorizer(cortexLogger);
            _headsetFinder = new HeadsetFinder(cortexLogger);

            _authorizer.OnAuthorized += OnAuthorized;
            _headsetFinder.OnHeadsetConnected += OnHeadsetConnected;
            _headsetFinder.OnHeadsetDisConnected += OnHeadsetDisconnected;
            this.cortexLogger=cortexLogger;
        }

        public async Task<bool> ConnectAsync(string wantedHeadsetId = "")
        {
            IsConnected = false;
            HeadsetId = null;

            cortexLogger.LogInfo("📡 Starting connection process...");

            var started = _authorizer.Start();
            if (!started)
            {
                cortexLogger.LogError("❌ WebSocket was already open or could not be opened.");
                return false;
            }

            // Check if token is already there before waiting
            if (!string.IsNullOrEmpty(_authorizer.CortexToken))
            {
                cortexLogger.LogInfo("✅ Already authorized (cached token)");
                CortexToken = _authorizer.CortexToken;
            }
            else
            {
                cortexLogger.LogInfo("🔐 Waiting for authorization...");
                var authorizedTcs = new TaskCompletionSource<bool>();
                void HandleAuthorized(object? sender, string token)
                {
                    CortexToken = token;
                    authorizedTcs.TrySetResult(true);
                    _authorizer.OnAuthorized -= HandleAuthorized;
                }

                _authorizer.OnAuthorized += HandleAuthorized;

                var authCompleted = await Task.WhenAny(authorizedTcs.Task, Task.Delay(10000));
                if (authCompleted != authorizedTcs.Task)
                {
                    cortexLogger.LogError("❌ Authorization timed out.");
                    _authorizer.OnAuthorized -= HandleAuthorized;
                    return false;
                }

                cortexLogger.LogInfo("🔐 Authorization complete");
            }

            if (!_headsetFinder.HasHeadsetConnected)
            {
                cortexLogger.LogInfo("🔍 Scanning and finding headset...");
                _headsetFinder.FindHeadset(wantedHeadsetId);

                var headsetTcs = new TaskCompletionSource<bool>();
                void HandleHeadsetConnected(object? s, string id)
                {
                    headsetTcs.TrySetResult(true);
                    _headsetFinder.OnHeadsetConnected -= HandleHeadsetConnected;
                }
                _headsetFinder.OnHeadsetConnected += HandleHeadsetConnected;

                var headsetConnected = await Task.WhenAny(headsetTcs.Task, Task.Delay(10000));
                if (headsetConnected != headsetTcs.Task)
                {
                    cortexLogger.LogError("❌ Headset connection timed out.");
                    return false;
                }
            }

            cortexLogger.LogInfo($"🎧 Headset ready: {HeadsetId}");
            IsConnected = true;
            return true;
        }

        public void Disconnect()
        {
            _headsetFinder.HasHeadsetConnected = false;
            IsConnected = false;
            HeadsetId = null;
            CortexToken = null;
            cortexLogger.LogInfo("🔌 Emotiv disconnected.");
        }

        private void OnAuthorized(object? sender, string token)
        {
            cortexLogger.LogInfo($"✅ OnAuthorized received cortexToken: {token}");
            CortexToken = token;
        }

        private void OnHeadsetConnected(object? sender, string headsetId)
        {
            cortexLogger.LogInfo($"✅ Headset connected: {headsetId}");
            IsConnected = true;
            HeadsetId = headsetId;
            HeadsetConnected?.Invoke(this, headsetId);
        }

        private void OnHeadsetDisconnected(object? sender, bool isDisconnected)
        {
            if (isDisconnected)
            {
                cortexLogger.LogInfo("⚠️ Headset was disconnected.");
                IsConnected = false;
                HeadsetId = null;
                HeadsetDisconnected?.Invoke(this, true);
            }
        }
    }
}
