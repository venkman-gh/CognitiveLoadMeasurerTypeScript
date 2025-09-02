
namespace CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts
{
    public class LineChartPoint
    {
        public double X { get; set; }
        public double Y { get; set; }
    }

    public class LineChartSeries
    {
        public string Name { get; set; } = string.Empty;
        public List<LineChartPoint> Points { get; set; } = new();
    }

    public class LineChartData
    {
        public List<LineChartSeries> Series { get; set; } = new();
    }


}
