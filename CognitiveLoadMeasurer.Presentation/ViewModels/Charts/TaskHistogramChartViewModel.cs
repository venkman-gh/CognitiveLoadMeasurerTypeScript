using LiveChartsCore.SkiaSharpView;
using LiveChartsCore;
using System.Collections.ObjectModel;

namespace CognitiveLoadMeasurer.Presentation.ViewModels.Charts
{
    public class TaskHistogramChartViewModel
    {
        public string TaskLabel { get; set; } = string.Empty;
        public ObservableCollection<ISeries> Series { get; set; } = new();
        public Axis[] XAxis { get; set; } = Array.Empty<Axis>();
        public Axis[] YAxis { get; set; } = Array.Empty<Axis>();
    }

}
