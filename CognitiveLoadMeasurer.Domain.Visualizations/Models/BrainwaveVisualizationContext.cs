namespace CognitiveLoadMeasurer.Domain.Visualizations.Models
{
    internal class BrainwaveVisualizationContext: VisualizationContext
    {

           // public IEnumerable<IVisualizationData> InputData { get; set; } //expects emotiv pow data
            public string OutputFolder { get; set; }
            public string FileName { get; set; }
            public string Extension { get; set; }

    }
}
