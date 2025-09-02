namespace CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts
{
    public class PowerBandsSample
    {
        public double Timestamp { get; set; }
        public Dictionary<string, double> Bands { get; set; } = new();
    }

}
