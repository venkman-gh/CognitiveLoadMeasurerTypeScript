namespace CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts
{
    public class ScatterChartPoint
    {
        public double X { get; set; } // Duration
        public double Y { get; set; } // Complexity
        public string? Label { get; set; }
        public int NrOfClicks { get; set; } // used for the color
    }

    public class ScatterChartData
    {
        public string SeriesName { get; set; } = string.Empty;
        public List<ScatterChartPoint> Points { get; set; } = new();
    }

}
