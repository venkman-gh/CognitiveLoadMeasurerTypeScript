using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using System.Collections.Concurrent;

namespace CognitiveLoadMeasurer.Presentation.Services
{
    public class AnimationService : IAnimationService
    {
        private readonly ConcurrentDictionary<Image, CancellationTokenSource> _runningAnimations = new();
        private readonly IAppLogger appLogger;

        public AnimationService(IAppLogger appLogger)
        {
            this.appLogger=appLogger;
        }
        public void StartOrbitAnimation(Image img, double speed, bool clockwise, double rowHeight, int col, int row)
        {
            StopAnimation(img); // Stop previous animation

            int direction = clockwise ? 1 : -1;
            double angle = Random.Shared.NextDouble() * 2 * Math.PI;

            // 🔁 Define image size to prevent edge overflow
            double imageSize = rowHeight * 0.6; // 60% of the grid cell
            img.WidthRequest = imageSize;
            img.HeightRequest = imageSize;

            double radius = (rowHeight - imageSize) / 2;

            double cellCenterX = (col + 0.5) * rowHeight;
            double cellCenterY = (row + 0.5) * rowHeight;

            var cts = new CancellationTokenSource();
            _runningAnimations[img] = cts;

            appLogger.LogInfo($"Starting orbit animation. Radius: {radius}");

            Application.Current.Dispatcher.StartTimer(TimeSpan.FromMilliseconds(16), () =>
            {
                if (cts.Token.IsCancellationRequested)
                    return false;

                angle += direction * speed * 0.01;
                angle %= 360;

                double newX = cellCenterX + radius * Math.Cos(angle);
                double newY = cellCenterY + radius * Math.Sin(angle);

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    img.TranslationX = newX - cellCenterX;
                    img.TranslationY = newY - cellCenterY;
                });

                return true;
            });
        }




        public void StartRotationAnimation(Image img, double speed, bool clockwise)
        {
            appLogger.LogInfo($"Starting rotation animation. Speed: {speed}, clockwise: {clockwise.ToString()}");

            StopAnimation(img); // Ensure any previous animation is stopped

            int direction = clockwise ? 1 : -1;
            var cts = new CancellationTokenSource();
            _runningAnimations[img] = cts;

            async void LoopRotation()
            {
                int randomDelayMs = Random.Shared.Next(0, 1500); //So not all images start rotating at the same time
                await Task.Delay(randomDelayMs);

                while (!cts.Token.IsCancellationRequested)
                {
                    await img.RotateTo(360 * direction, (uint)(10000 / speed), Easing.Linear);
                    img.Rotation = 0;
                }
            }

            LoopRotation();
        }

        public void StopAnimation(Image img)
        {
            if (_runningAnimations.TryGetValue(img, out var cts))
            {
                appLogger.LogInfo($"Stopping animation for: {img.Source}");
                cts.Cancel();
                _runningAnimations.TryRemove(img, out _);
            }
        }

        public void StopAllAnimations()
        {
            appLogger.LogInfo("Stopping all animations (if running)");
            foreach (var cts in _runningAnimations.Values)
            {
                cts.Cancel();
            }
            _runningAnimations.Clear();
        }
    }
}