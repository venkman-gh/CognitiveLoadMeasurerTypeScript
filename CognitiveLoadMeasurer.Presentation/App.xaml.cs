using CognitiveLoadMeasurer.Domain;
using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.Presentation.ViewModels;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using System.Diagnostics;
using WinRT.Interop;

namespace CognitiveLoadMeasurer.Presentation
{
    public partial class App : Application

    {
        private readonly ILocalAppSettings localAppSettings;
        private readonly AppWindowService appWindowService;
        private readonly IAnimationService animationService;
        private readonly EmotivControlPanelViewModel emotivControlPanelViewModel;
        private readonly CortexAppSettingsProvider cortexAppSettingsProvider;

        public App
            (
            ILocalAppSettings localAppSettings, 
            AppWindowService appWindowService, 
            IAnimationService animationService, 
            EmotivControlPanelViewModel emotivControlPanelViewModel,
            CortexAppSettingsProvider cortexAppSettingsProvider
            )
        {
            InitializeComponent();
            this.localAppSettings=localAppSettings;
            this.appWindowService=appWindowService;
            this.animationService=animationService;
            this.emotivControlPanelViewModel=emotivControlPanelViewModel;
            this.cortexAppSettingsProvider=cortexAppSettingsProvider;
            var outputFolder = localAppSettings.GetOutputFolder();
            if (string.IsNullOrEmpty(outputFolder))
            {
                localAppSettings.SetDefaultOutputFolder();
            } 
            var tobiiProEyeTrackerManagerPath = localAppSettings.GetPathToTobiiProEyeTrackerManagerExe();
            if(string.IsNullOrEmpty(tobiiProEyeTrackerManagerPath))
            {
                localAppSettings.SetDefaultPathToTobiiProEyeTrackerManagerExe();
            }
            double appWidthPercentage = localAppSettings.GetAppWidthPercentage();
            if (appWidthPercentage <= 0)
            {
                localAppSettings.SetAppWidthPercentage(0.8);
            } else
            {
                appWindowService.AppWidthPercentage = appWidthPercentage;
            }
            var storedKeys = localAppSettings.GetSelectedEmotivStreams();
            foreach (var option in emotivControlPanelViewModel.StreamOptions)
            {
                option.IsSelected = storedKeys.Contains(option.Key);
            }

            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
            TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;


        }

        private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                var outputFolder = localAppSettings.GetOutputFolder();
                var path = Path.Combine(outputFolder, "unhandled.log");
                File.AppendAllText(path, $"[{DateTime.Now}] {e.ExceptionObject}\n");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to log unhandled exception: {ex.Message}");
            }
        }

        private void OnUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            try
            {
                var outputFolder = localAppSettings.GetOutputFolder();
                var path = Path.Combine(outputFolder, "unobserved.log");
                File.AppendAllText(path, $"[{DateTime.Now}] {e.Exception.Message}\n");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to log task exception: {ex.Message}");
            }
        }


        protected override void OnSleep()
        {
            animationService.StopAllAnimations(); // When any animations are running on the TaskConfigurationPreviewpage / ParticipantTaskPage, the animation loop should be stopped before the UI is being destroyed. 
        }

        protected override Window CreateWindow(IActivationState activationState)
        {
            var window = new Window(new AppShell())
            {
                MinimumWidth = CoreConstants.AppWidth,
                MinimumHeight = CoreConstants.AppHeight
            };
#if WINDOWS
            window.Created += (s, e) => //Makes sure the app starts in fullscreen mode
            {
                // Get the native WinUI 3 window.
                var nativeWindow = (Microsoft.UI.Xaml.Window)window.Handler.PlatformView;
                // Retrieve the window handle (nint) for the native window.
                var hwnd = WindowNative.GetWindowHandle(nativeWindow);
                // Get the WindowId using the window handle.
                var windowId = Win32Interop.GetWindowIdFromWindow(hwnd);
                // Retrieve the AppWindow from the windowId.
                var appWindow = AppWindow.GetFromWindowId(windowId);
                // Maximize using the OverlappedPresenter.
                if (appWindow.Presenter is OverlappedPresenter presenter)
                {
                    presenter.Maximize();
                }
            };
#endif
            return window;

        }
    }
}

