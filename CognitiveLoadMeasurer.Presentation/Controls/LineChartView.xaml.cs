using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Maui;
using System.Diagnostics;

namespace CognitiveLoadMeasurer.Presentation.Controls
{
    public partial class LineChartView : BaseChartView
    {
        public LineChartView()
        {
            InitializeComponent();
            Debug.WriteLine("✅ LineChartView initialized");
        }

        public static readonly BindableProperty SeriesProperty =
            BindableProperty.Create(nameof(Series), typeof(IEnumerable<ISeries>), typeof(LineChartView), propertyChanged: OnSeriesChanged);

        public IEnumerable<ISeries> Series
        {
            get => (IEnumerable<ISeries>)GetValue(SeriesProperty);
            set
            {
                Debug.WriteLine($"📈 Setting Series with {value?.Count()} entries");
                SetValue(SeriesProperty, value);
            }
        }

        private static void OnSeriesChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Debug.WriteLine("🔁 Series changed");

            var control = (LineChartView)bindable;
            var series = newValue as IEnumerable<ISeries>;

            if (series != null)
            {
                var chart = control.LineChartRoot.FindByName<CartesianChart>("LineChart");
                if (chart != null)
                {
                    chart.Series = series;
                    Debug.WriteLine($"✅ Series applied to chart: {series.Count()} series");
                }
                else
                {
                    Debug.WriteLine("❌ Chart not found when applying Series");
                }
            }
            else
            {
                Debug.WriteLine("❌ New series value is null or invalid");
            }
        }

        public static readonly BindableProperty XAxisProperty =
            BindableProperty.Create(nameof(XAxis), typeof(IEnumerable<Axis>), typeof(LineChartView), propertyChanged: OnXAxisChanged);

        public IEnumerable<Axis> XAxis
        {
            get => (IEnumerable<Axis>)GetValue(XAxisProperty);
            set
            {
                Debug.WriteLine($"📊 Setting XAxis with {value?.Count()} axes");
                SetValue(XAxisProperty, value);
            }
        }

        private static void OnXAxisChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Debug.WriteLine("🔁 XAxis changed");

            var control = (LineChartView)bindable;
            var axes = newValue as IEnumerable<Axis>;

            if (axes != null)
            {
                var chart = control.LineChartRoot.FindByName<CartesianChart>("LineChart");
                if (chart != null)
                {
                    chart.XAxes = axes;
                    Debug.WriteLine($"✅ XAxis applied to chart: {axes.Count()} axes");
                }
                else
                {
                    Debug.WriteLine("❌ Chart not found when applying XAxis");
                }
            }
            else
            {
                Debug.WriteLine("❌ New XAxis value is null or invalid");
            }
        }

        public static readonly BindableProperty YAxisProperty =
            BindableProperty.Create(nameof(YAxis), typeof(IEnumerable<Axis>), typeof(LineChartView), propertyChanged: OnYAxisChanged);

        public IEnumerable<Axis> YAxis
        {
            get => (IEnumerable<Axis>)GetValue(YAxisProperty);
            set
            {
                Debug.WriteLine($"📉 Setting YAxis with {value?.Count()} axes");
                SetValue(YAxisProperty, value);
            }
        }

        private static void OnYAxisChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Debug.WriteLine("🔁 YAxis changed");

            var control = (LineChartView)bindable;
            var axes = newValue as IEnumerable<Axis>;

            if (axes != null)
            {
                var chart = control.LineChartRoot.FindByName<CartesianChart>("LineChart");
                if (chart != null)
                {
                    chart.YAxes = axes;
                    Debug.WriteLine($"✅ YAxis applied to chart: {axes.Count()} axes");
                }
                else
                {
                    Debug.WriteLine("❌ Chart not found when applying YAxis");
                }
            }
            else
            {
                Debug.WriteLine("❌ New YAxis value is null or invalid");
            }
        }

        public static readonly BindableProperty ChartLabelProperty =
            BindableProperty.Create(nameof(ChartLabel), typeof(string), typeof(LineChartView), defaultBindingMode: BindingMode.OneWay);

        public string ChartLabel
        {
            get => (string)GetValue(ChartLabelProperty);
            set
            {
                Debug.WriteLine($"🏷️ ChartLabel set to: {value}");
                SetValue(ChartLabelProperty, value);
            }
        }
    }
}
