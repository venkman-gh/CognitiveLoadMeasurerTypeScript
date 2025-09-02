using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.Infrastructure.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{
    public partial class EmotivControlPanelViewModel : ObservableObject
    {
        private readonly IEmotivConnector connector;
        private readonly ILocalAppSettings localAppSettings;
        private bool _isConnecting;

        public ObservableCollection<EmotivStreamOption> StreamOptions { get; } = new()
    {
        new EmotivStreamOption { Name = "Band Power", Key = "pow", StreamType = EmotivStreamType.PowerBands },
        new EmotivStreamOption { Name = "Motion Data", Key = "mot", StreamType = EmotivStreamType.Motion },
        new EmotivStreamOption { Name = "Performance Metrics", Key = "met", StreamType = EmotivStreamType.PerformanceMetrics },
        new EmotivStreamOption { Name = "EEG (Requires license)", Key = "eeg", StreamType = EmotivStreamType.RawEEG },
    };

        [ObservableProperty]
        private bool useHeadset;

        [ObservableProperty]
        private bool isConnected;
        [ObservableProperty]
        private string appClientId;

        [ObservableProperty]
        private string appClientSecret;

        [ObservableProperty]
        private string connectionMessage = "Headset not enabled...";

        [ObservableProperty]
        private TimestampFormat timestampFormat;
        public IEnumerable<TimestampFormat> AvailableTimestampFormats => Enum.GetValues<TimestampFormat>();


        public EmotivControlPanelViewModel(IEmotivConnector connector,  ILocalAppSettings localAppSettings)
        {
            this.connector = connector;
            this.localAppSettings=localAppSettings;
            useHeadset = Preferences.Get(nameof(UseHeadset), false);
            connector.HeadsetConnected += OnHeadsetConnected;
            connector.HeadsetDisconnected += OnHeadsetDisconnected;
            InitializeCortexDefaults();            
        }




        private void InitializeCortexDefaults()
        {
            // Apply defaults if not already stored
            if (string.IsNullOrWhiteSpace(localAppSettings.GetEmotivClientId()))
            {
                AppClientId = "FSJ6sasdPbK5XZHQ2iQBhG9TSkzwKryKIP8Ijp3s";
            } else
            {
                AppClientId = localAppSettings.GetEmotivClientId();
            }

            if (string.IsNullOrWhiteSpace(localAppSettings.GetEmotivClientSecret()))
            {
                AppClientSecret = "mYTvoPMLLOWDGlrqzVYs3J82WnVPZbeGzhRxW4SeDgACirDDs7I5fR9qxKaQn2AKaZpxcf3MEo8ASVQqUfqHiGHpRaPHj5E5vkUjEJEtB6JfohbRSPwCCSrP8je7JFIG";
            } else
            {
                AppClientSecret = localAppSettings.GetEmotivClientSecret();
            }

            TimestampFormat = localAppSettings.GetEmotivTimestampFormat();
        }



        public void SaveSelectedStreamKeys()
        {
            var selected = StreamOptions
                .Where(x => x.IsSelected)
                .Select(x => x.Key)
                .ToList();

            localAppSettings.SaveSelectedEmotivStreams(selected);
        }

        public async Task InitializeHeadsetAsync()
        {
            if (UseHeadset)
            {
                await SetUseHeadsetAsync(true);
            }
        }


        partial void OnUseHeadsetChanged(bool value)
        {
            _ = SetUseHeadsetAsync(value);
        }


        private async Task SetUseHeadsetAsync(bool enabled)
        {
            Preferences.Set(nameof(UseHeadset), enabled);

            if (enabled)
            {
                await ConnectAsync();
            }
            else
            {
                connector.Disconnect();
                IsConnected = false;
                ConnectionMessage = "Headset disabled by user.";
            }
        }

        private async Task ConnectAsync()
        {
            if (!UseHeadset || IsConnected || _isConnecting)
                return;

            _isConnecting = true;
            ConnectionMessage = "🔍 Searching for headset...";

            var success = await connector.ConnectAsync(string.Empty);

            _isConnecting = false;

            if (!UseHeadset) return; // 🛑 User disabled during async connect

            if (!success)
            {
                ConnectionMessage = "❌ No headset found. Please check the connection and try again.";
                IsConnected = false;
            }
            else
            {
                // Optionally set a success message here, but your OnHeadsetConnected already updates that.
            }
        }

        private void OnHeadsetConnected(object sender, string headsetId)
        {
            if (!UseHeadset)
            {
                Console.WriteLine("🔁 Headset connected but user has headset disabled — ignoring.");
                return;
            }

            IsConnected = true;
            ConnectionMessage = $"🎧 Headset Connected: {headsetId}";
        }


        private void OnHeadsetDisconnected(object sender, bool isDisconnected)
        {
            if (!UseHeadset)
                return;

            IsConnected = false;
            ConnectionMessage = "❌ Headset Disconnected";
        }


        partial void OnAppClientIdChanged(string value)
        {
            localAppSettings.SetEmotivClientId(value);
        }

        partial void OnAppClientSecretChanged(string value)
        {
            localAppSettings.SetEmotivClientSecret(value);
        }

        partial void OnTimestampFormatChanged(TimestampFormat value)
        {
            localAppSettings.SetEmotivTimestampFormat(value);
        }


    }

}
