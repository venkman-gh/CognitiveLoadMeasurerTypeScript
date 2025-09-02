using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;

namespace CognitiveLoadMeasurer.Presentation.Models.Charts
{
    public class ChartBuilderResult
    {
        public List<ISeries> Series { get; set; } = new();
        public Axis[] XAxis { get; set; } = Array.Empty<Axis>();
        public Axis[] YAxis { get; set; } = Array.Empty<Axis>();
        public string CorrelationLabel { get; set; } = string.Empty;
    }

}
