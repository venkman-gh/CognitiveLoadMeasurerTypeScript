#if MACCATALYST
using UIKit;
using Foundation;
namespace CognitiveLoadMeasurer.Presentation.Platforms.MacCatalyst
{
    public class FullScreenService : IFullScreenService
    {
        public void SetFullScreen(Window window, bool isFullScreen)
        {
            var nsWindow = UIKit.UIApplication.SharedApplication
                .ConnectedScenes
                .ToArray()
                .OfType<UIWindowScene>()
                .SelectMany(scene => scene.Windows)
                .FirstOrDefault(w => w.IsKeyWindow)?
                .WindowScene?
                .Titlebar?
                .PerformSelector(new ObjCRuntime.Selector(isFullScreen ? "toggleFullScreen:" : "toggleFullScreen:"), null, 0);
        
            // The above selector toggles fullscreen mode.
            // If this does not work smoothly, an alternative method:
            UIApplication.SharedApplication.SetStatusBarHidden(isFullScreen, UIStatusBarAnimation.Slide);
        }
    }
}
#endif
