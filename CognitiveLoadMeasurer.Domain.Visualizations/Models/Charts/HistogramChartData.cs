namespace CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts
{
    public class HistogramBar
    {
        public string Label { get; set; } = string.Empty; // e.g., "2–4s"
        public double RangeStart { get; set; }
        public double RangeEnd { get; set; }
        public int Count { get; set; }
    }

    public class HistogramChartData
    {
        public string TaskNr { get; set; } = string.Empty;
        public List<HistogramBar> Bars { get; set; } = new();
    }

}
