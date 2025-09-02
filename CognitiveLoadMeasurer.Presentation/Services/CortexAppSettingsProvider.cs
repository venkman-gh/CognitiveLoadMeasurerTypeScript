using CognitiveLoadMeasurer.UseCases.Services.Interfaces;

namespace CognitiveLoadMeasurer.Presentation.Services
{
    public class CortexAppSettingsProvider
    {
        private readonly ILocalAppSettings localAppSettings;


        public string AppClientId { get; private set; }
        public string AppClientSecret { get; private set; }

        public CortexAppSettingsProvider(ILocalAppSettings localAppSettings)
        {
            // Load from Preferences or default fallback
            AppClientId = localAppSettings.GetEmotivClientId();
            AppClientSecret = localAppSettings.GetEmotivClientSecret();
            this.localAppSettings=localAppSettings;
        }

        public void Set(string clientId, string clientSecret)
        {
            localAppSettings.SetEmotivClientId(clientId);
            localAppSettings.SetEmotivClientSecret(clientSecret);
        }
    }

}
