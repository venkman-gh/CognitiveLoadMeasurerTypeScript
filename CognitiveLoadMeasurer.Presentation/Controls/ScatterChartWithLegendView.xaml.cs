using LiveChartsCore.SkiaSharpView;
using LiveChartsCore;

namespace CognitiveLoadMeasurer.Presentation.Controls;

public partial class ScatterChartWithLegendView : BaseChartView
{
    public ScatterChartWithLegendView()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(ScatterChartWithLegendView), string.Empty);

    public static readonly BindableProperty SeriesProperty = BindableProperty.Create(
        nameof(Series), typeof(IList<ISeries>), typeof(ScatterChartWithLegendView), null);

    public static readonly BindableProperty XAxisProperty = BindableProperty.Create(
        nameof(XAxis), typeof(IEnumerable<Axis>), typeof(ScatterChartWithLegendView), null);

    public static readonly BindableProperty YAxisProperty = BindableProperty.Create(
        nameof(YAxis), typeof(IEnumerable<Axis>), typeof(ScatterChartWithLegendView), null);

    public static readonly BindableProperty CorrelationLabelProperty = BindableProperty.Create(
        nameof(CorrelationLabel), typeof(string), typeof(ScatterChartWithLegendView), string.Empty);

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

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

    public string CorrelationLabel
    {
        get => (string)GetValue(CorrelationLabelProperty);
        set => SetValue(CorrelationLabelProperty, value);
    }
}
