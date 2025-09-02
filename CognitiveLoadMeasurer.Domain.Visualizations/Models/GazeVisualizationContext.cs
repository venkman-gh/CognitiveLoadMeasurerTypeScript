using SkiaSharp;

namespace CognitiveLoadMeasurer.Domain.Visualizations.Models
{

    public class GazeVisualizationContext : VisualizationContext, IGazeVisualizationContext
    {
        public string InputDataPathGaze { get; set; }        
        public string InputDataPathScanpath { get; set; }      
        public string ScreenshotPath { get; set; }          
        public string OutputFolder { get; set; }
        public string FileName { get; set; }
        public string Extension { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public SKBitmap ScreenshotImage { get; set; }

    }
}
