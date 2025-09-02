namespace CognitiveLoadMeasurer.Domain.Visualizations.Models.Progress
{
    public class VisualizationJob
    {
        public VisualizationContext Context { get; set; }
        public string OutputFolder { get; set; }
        public string FileName { get; set; }
        public string OutputExtension { get; set; } = CoreConstants.ImageExtension.ToString();
    }


}
