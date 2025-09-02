using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;

namespace CognitiveLoadMeasurer.Presentation.Controls
{
    public partial class HistogramChartView : BaseChartView
    {
        public HistogramChartView()
        {
            InitializeComponent();
        }

        public static readonly BindableProperty SeriesProperty = BindableProperty.Create(
            nameof(Series), typeof(IList<ISeries>), typeof(HistogramChartView), null);

        public static readonly BindableProperty XAxisProperty = BindableProperty.Create(
            nameof(XAxis), typeof(IEnumerable<Axis>), typeof(HistogramChartView), null);

        public static readonly BindableProperty YAxisProperty = BindableProperty.Create(
            nameof(YAxis), typeof(IEnumerable<Axis>), typeof(HistogramChartView), null);

        public IList<ISeries> Series
        {
            get => (IList<ISeries>)GetValue(SeriesProperty);
            set => SetValue(SeriesProperty, value);
        }

        public IEnumerable<Axis> XAxis
        {
            get => (IEnumerable<Axis>)GetValue(XAxisProperty);
            set => SetValue(XAxisProperty, value);
        }

        public IEnumerable<Axis> YAxis
        {
            get => (IEnumerable<Axis>)GetValue(YAxisProperty);
            set => SetValue(YAxisProperty, value);
        }
    }
}
