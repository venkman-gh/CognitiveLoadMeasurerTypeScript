using CommunityToolkit.Mvvm.ComponentModel;

namespace CognitiveLoadMeasurer.Presentation.Services
{
    public partial class AppWindowService : ObservableObject
    {
        [ObservableProperty]
        private double windowWidth = 1000;
        [ObservableProperty]
        private double windowHeight = 800;
        [ObservableProperty]
        private double appWidthPercentage = 0.8;

        public void UpdateWindowSize(double width, double height)
        {
            WindowWidth = width;
            WindowHeight = height;
        }

        public double GetDisplayWidth()
        {
            var displayInfo = DeviceDisplay.MainDisplayInfo;
            return displayInfo.Width / displayInfo.Density;
        }

        /// <summary>
        /// Returns the device display height (in device-independent units).
        /// </summary>
        public double GetDisplayHeight()
        {
            var displayInfo = DeviceDisplay.MainDisplayInfo;
            return displayInfo.Height / displayInfo.Density;
        }


        /// <summary>
        /// Returns the available height of the current page, excluding the .NET MAUI app title bar.
        /// </summary>
        /// <param name="page">The current page instance from which the height is retrieved.</param>
        /// <returns>The usable height of the app window, excluding the title bar.</returns>
        public double GetUsableWindowHeight(Page page)
        {
            if (page == null)
                return 0;

            return page.Height; 
        }

        public double GetFullScreenHeight()
        {
            var displayInfo = DeviceDisplay.MainDisplayInfo;
            return displayInfo.Height / displayInfo.Density;
        }



    }
}
