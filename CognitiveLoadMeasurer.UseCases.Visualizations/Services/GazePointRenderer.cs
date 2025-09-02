using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models;
using SkiaSharp;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Services
{
    public class GazePointRenderer : VisualizationRenderer<GazeVisualizationData>
    {
        public override void Draw()
        {
            if (BaseContext is not IGazeVisualizationContext context)
                throw new ArgumentException("Invalid context for gaze point visualization.");

            if (context.ScreenshotImage == null)
                throw new InvalidOperationException("Screenshot image is not loaded. Make sure PathToScreenshot is valid.");

            using var canvas = new SKCanvas(context.ScreenshotImage);

            var paint = new SKPaint
            {
                Color = SKColors.Red.WithAlpha(128),
                IsAntialias = true,
                Style = SKPaintStyle.Fill
            };

            int width = (int)context.Width;
            int height = (int)context.Height;

            foreach (var gaze in Data)
            {
                float x = (float)(gaze.X * width);
                float y = (float)(gaze.Y * height);

                canvas.DrawCircle(x, y, 10, paint);
            }

            canvas.Flush();
        }
    }
}
