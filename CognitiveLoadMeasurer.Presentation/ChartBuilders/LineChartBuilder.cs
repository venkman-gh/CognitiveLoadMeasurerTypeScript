using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;
using CognitiveLoadMeasurer.Presentation.Models.Charts;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace CognitiveLoadMeasurer.Presentation.ChartBuilders
{
    public class LineChartBuilder : IChartBuilder<LineChartData>
    {
        public ChartBuilderResult Build(LineChartData data)
        {
            var result = new ChartBuilderResult();

            if (data.Series.Count == 0)
                return result;

            double minX = data.Series.SelectMany(s => s.Points).Min(p => p.X);
            double maxX = data.Series.SelectMany(s => s.Points).Max(p => p.X);
            double maxY = data.Series.SelectMany(s => s.Points).Max(p => p.Y);

            foreach (var seriesData in data.Series)
            {
                var lineSeries = new LineSeries<ObservablePoint>
                {
                    Name = seriesData.Name,
                    Values = seriesData.Points.Select(p => new ObservablePoint(p.X, p.Y)).ToList(),
                    GeometrySize = 0,
                    Stroke = new SolidColorPaint(SKColors.Blue) { StrokeThickness = 2 },
                    Fill = null
                };

                result.Series.Add(lineSeries);
            }

            result.XAxis = new[]
            {
                new Axis
                {
                    Name = "Time (s)",
                    MinLimit = minX,
                    MaxLimit = maxX,
                    Labeler = value => value.ToString("F0"),
                    SeparatorsPaint = new SolidColorPaint(SKColors.LightGray) { StrokeThickness = 1 }
                }
            };

            result.YAxis = new[]
            {
                new Axis
                {
                    Name = "Amplitude",
                    MinLimit = 0,
                    MaxLimit = Math.Ceiling(maxY * 1.1),
                    Labeler = value => value.ToString("F1"),
                    SeparatorsPaint = new SolidColorPaint(SKColors.LightGray) { StrokeThickness = 1 }
                }
            };

            return result;
        }
    }
}
