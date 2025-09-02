using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using SkiaSharp;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Services
{
    public class GazeHeatmapRenderer : VisualizationRenderer<GazeVisualizationData>
    {
        public override void Draw()
        {
            if (BaseContext is not IGazeVisualizationContext context)
                throw new ArgumentException("Invalid context for gaze heatmap rendering");

            if (context.ScreenshotImage == null)
                throw new InvalidOperationException("Image is not loaded.");

            using var canvas = new SKCanvas(context.ScreenshotImage);
            var heatmapBitmap = GenerateHeatmap(context);

            using var paint = new SKPaint
            {
                ImageFilter = SKImageFilter.CreateBlur(5, 5)
            };

            canvas.DrawBitmap(heatmapBitmap, 0, 0, paint);
        }

        private SKBitmap GenerateHeatmap(IGazeVisualizationContext context)
        {
            int width = (int)context.Width;
            int height = (int)context.Height;
            double bandwidth = 50;
            double cutoff = 100;

            double[,] heat = new double[width, height];

            foreach (var gaze in Data)
            {
                int centerX = (int)(gaze.X * width);
                int centerY = (int)(gaze.Y * height);

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        double dx = x - centerX;
                        double dy = y - centerY;
                        double distanceSquared = dx * dx + dy * dy;

                        if (distanceSquared <= cutoff * cutoff)
                        {
                            heat[x, y] += Math.Exp(-distanceSquared / (2 * bandwidth * bandwidth));
                        }
                    }
                }
            }

            var heatmap = new SKBitmap(width, height);
            double maxHeat = heat.Cast<double>().Max();
            double minHeat = heat.Cast<double>().Min();

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (heat[x, y] > 0)
                    {
                        double normalized = (heat[x, y] - minHeat) / (maxHeat - minHeat);
                        heatmap.SetPixel(x, y, GetColorForHeat(normalized));
                    }
                }
            }

            return heatmap;
        }

        private SKColor GetColorForHeat(double normalizedHeat)
        {
            return normalizedHeat switch
            {
                < 0.25 => new SKColor(144, 238, 144, 128),
                < 0.5 => new SKColor(255, 255, 0, 128),
                < 0.75 => new SKColor(255, 165, 0, 128),
                _ => new SKColor(255, 0, 0, 128),
            };
        }
    }


}
