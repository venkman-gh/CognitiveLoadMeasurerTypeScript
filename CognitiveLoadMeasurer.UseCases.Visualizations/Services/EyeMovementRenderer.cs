using SkiaSharp;
using CognitiveLoadMeasurer.Domain.Visualizations.Models;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Services
{
    public class EyeMovementRenderer : VisualizationRenderer<EyeMovementVisualizationData>
    {
        public override void Draw()
        {
            if (BaseContext is not IGazeVisualizationContext context)
                throw new ArgumentException("Invalid context for eye movement visualization.");

            if (context.ScreenshotImage == null)
                throw new InvalidOperationException("Screenshot image is not loaded.");

            using var canvas = new SKCanvas(context.ScreenshotImage);

            var orderedData = Data.OrderBy(d => d.SequenceNumber).ToList();

            SKPaint fixationPaint = new SKPaint
            {
                Color = SKColors.Red.WithAlpha(150),
                IsAntialias = true,
                Style = SKPaintStyle.Fill
            };

            SKPaint saccadePaint = new SKPaint
            {
                Color = SKColors.Green,
                StrokeWidth = 3,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke
            };

            var font = new SKFont
            {
                Size = 24
            };

            var textPaint = new SKPaint
            {
                Color = SKColors.White,
                IsAntialias = true,
            };


            int width = (int)context.Width;
            int height = (int)context.Height;
            double minDuration = Data.Min(d => d.DurationTimeSpan.TotalMilliseconds);
            double maxDuration = Data.Max(d => d.DurationTimeSpan.TotalMilliseconds);

            float minRadius = 10f;
            float maxRadius = 50f;
            int fixationCounter = 1;
            EyeMovementVisualizationData previousFixation = null;

            foreach (var movement in orderedData)
            {
                float x = (float)(movement.X * width);
                float y = (float)(movement.Y * height);

                if (movement.MovementType == "Fixation")
                {
                    float normalizedDuration = (float)((movement.DurationTimeSpan.TotalMilliseconds - minDuration) / (maxDuration - minDuration));

                    if (float.IsNaN(normalizedDuration) || float.IsInfinity(normalizedDuration))
                        normalizedDuration = 0.5f;

                    float radius = minRadius + (normalizedDuration * (maxRadius - minRadius));
                    canvas.DrawCircle(x, y, radius, fixationPaint);
                    canvas.DrawText(
                        fixationCounter.ToString(),
                        x,
                        y,
                        SKTextAlign.Center,
                        font,
                        textPaint
                    );

                    if (previousFixation != null)
                    {
                        float prevX = (float)(previousFixation.X * width);
                        float prevY = (float)(previousFixation.Y * height);
                        canvas.DrawLine(prevX, prevY, x, y, saccadePaint);
                    }

                    previousFixation = movement;
                    fixationCounter++;
                }
            }

            canvas.Flush();
        }
    }
}
