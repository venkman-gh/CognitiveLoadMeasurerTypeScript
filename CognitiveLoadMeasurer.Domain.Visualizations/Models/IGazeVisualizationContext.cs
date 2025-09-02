using SkiaSharp;

namespace CognitiveLoadMeasurer.Domain.Visualizations.Models
{
    public interface IGazeVisualizationContext
    {

        double Width { get; }
        double Height { get; }
        public string ScreenshotPath { get; set; }

        SKBitmap ScreenshotImage { get; set; }
    }

}




