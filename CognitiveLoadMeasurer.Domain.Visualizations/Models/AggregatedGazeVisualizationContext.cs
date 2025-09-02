using SkiaSharp;

namespace CognitiveLoadMeasurer.Domain.Visualizations.Models
{
    public class AggregatedGazeVisualizationContext : VisualizationContext, IGazeVisualizationContext
    {
        public List<string> InputDataPathsGaze { get; set; } = new();
        public string ScreenshotPath { get; set; }
        public string OutputFolder { get; set; }
        public string FileName { get; set; }
        public string Extension { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public SKBitmap ScreenshotImage { get; set; }
    }

}
