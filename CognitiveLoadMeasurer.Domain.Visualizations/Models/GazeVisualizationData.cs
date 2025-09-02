namespace CognitiveLoadMeasurer.Domain.Visualizations.Models
{
    public class GazeVisualizationData : IVisualizationData
    {
        //used to hold emotiv cortex data to convert to a visualization
        public long Timestamp { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
       // public string Eye { get; set; } // optional
    }

}
