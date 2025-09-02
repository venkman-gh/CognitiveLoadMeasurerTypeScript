
#if WINDOWS
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using WinRT.Interop;
using MauiApp = Microsoft.Maui.Controls.Application;


public class FullScreenService : IFullScreenService
{
    public void EnterFullScreenForCurrentWindow()
    {
        var nativeWindow = MauiApp.Current.Windows.FirstOrDefault()?.Handler?.PlatformView as Microsoft.UI.Xaml.Window;
        if (nativeWindow is null) return;

        var hwnd = WindowNative.GetWindowHandle(nativeWindow);
        var windowId = Win32Interop.GetWindowIdFromWindow(hwnd);
        var appWindow = AppWindow.GetFromWindowId(windowId);

        // Save the current window position
        var currentPosition = appWindow.Position;

        // Set the window's position explicitly to its current position
        appWindow.Move(new Windows.Graphics.PointInt32(0, 0));

        // Now set the window to fullscreen
        appWindow.SetPresenter(AppWindowPresenterKind.FullScreen);
    }



    public void ExitFullScreenForCurrentWindow()
    {
        var nativeWindow = MauiApp.Current.Windows.FirstOrDefault()?.Handler?.PlatformView as Microsoft.UI.Xaml.Window;
        if (nativeWindow is null) return;

        var hwnd = WindowNative.GetWindowHandle(nativeWindow);
        var windowId = Win32Interop.GetWindowIdFromWindow(hwnd);
        var appWindow = AppWindow.GetFromWindowId(windowId);
        appWindow.SetPresenter(AppWindowPresenterKind.Default);
    }
}
#endif
