namespace CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs.Charts
{
    public class HistogramChartInputDto
    {
        public string TaskNr { get; set; } = string.Empty;
        public List<HistogramBarDto> Bars { get; set; } = new();
        public double YAxisMaxLimit { get; set; }
    }

    public class HistogramBarDto
    {
        public string Label { get; set; } = string.Empty;
        public double RangeStart { get; set; }
        public double RangeEnd { get; set; }
        public int Count { get; set; }
    }

}
