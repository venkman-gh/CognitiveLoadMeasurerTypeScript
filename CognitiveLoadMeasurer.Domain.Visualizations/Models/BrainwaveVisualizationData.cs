namespace CognitiveLoadMeasurer.Domain.Visualizations.Models
{
    public class BrainwaveVisualizationData : IVisualizationData
    {
        public DateTime Timestamp { get; set; }
        public double Alpha { get; set; }
        public double Beta { get; set; }
        public double Theta { get; set; }
    }

}
