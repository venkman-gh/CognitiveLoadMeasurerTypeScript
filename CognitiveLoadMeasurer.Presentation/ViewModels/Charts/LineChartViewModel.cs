using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System.Collections.ObjectModel;

namespace CognitiveLoadMeasurer.Presentation.ViewModels.Charts
{
    public class LineChartViewModel
    {
        public string ChartLabel { get; set; } = string.Empty;
        public ObservableCollection<ISeries> Series { get; set; } = new();
        public Axis[] XAxis { get; set; } = Array.Empty<Axis>();
        public Axis[] YAxis { get; set; } = Array.Empty<Axis>();
    }

}
