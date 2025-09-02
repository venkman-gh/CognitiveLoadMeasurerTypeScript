using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.Views.MenuBar;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{
    public partial class BaseViewModel : ObservableObject
    {
        private readonly AppWindowService appWindowService;

        [ObservableProperty]
        private double windowWidth = 1000;
        [ObservableProperty]
        private double windowHeight = 800;
        [ObservableProperty]
        private double appWidthPercentage = 0.8; 

        public BaseViewModel(AppWindowService appWindowService)
        {
            this.appWindowService = appWindowService;

            // Listen for property changes in UISettingsService
            this.appWindowService.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(this.appWindowService.WindowWidth))
                {   
                    WindowWidth = this.appWindowService.WindowWidth; 
                }
                if (e.PropertyName == nameof(this.appWindowService.WindowHeight))
                {
                    WindowHeight = this.appWindowService.WindowHeight;
                }
                if (e.PropertyName == nameof(this.appWindowService.AppWidthPercentage))
                {
                    AppWidthPercentage = this.appWindowService.AppWidthPercentage;
                }
            };

            // Set initial values
            WindowWidth = this.appWindowService.WindowWidth;
            WindowHeight = this.appWindowService.WindowHeight;
            AppWidthPercentage = this.appWindowService.AppWidthPercentage;
        }

        public void UpdateScreenSize(double width, double height)
        {
            this.appWindowService.UpdateWindowSize(width, height);
        }


        public async Task GoToGeneralSettings()
        {

            var currentRoute = Shell.Current.CurrentState.Location.OriginalString;
            await Shell.Current.GoToAsync($"{nameof(GeneralSettingsPage)}?unique={currentRoute}");
        }



        public async Task GoToEmotivSettings()
        {
            var currentRoute = Shell.Current.CurrentState.Location.OriginalString; 
            await Shell.Current.GoToAsync($"{nameof(EmotivSettingsPage)}?unique={currentRoute}");
        }



        public async Task GoToEyeTrackerSettings()
        {
            var currentRoute = Shell.Current.CurrentState.Location.OriginalString;
            await Shell.Current.GoToAsync($"{nameof(EyeTrackerSettingsPage)}?fromPage={Uri.EscapeDataString(currentRoute)}");
        }




    }
}
