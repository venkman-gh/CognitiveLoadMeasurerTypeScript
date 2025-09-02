using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;
using CognitiveLoadMeasurer.Presentation.Models.Charts;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using MathNet.Numerics;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.Statistics;
using Newtonsoft.Json;
using SkiaSharp;
using System.Globalization;

namespace CognitiveLoadMeasurer.Presentation.ChartBuilders;

public class ScatterChartBuilder : IChartBuilder<ScatterChartData>
{
    public ChartBuilderResult Build(ScatterChartData data)
    {
        var points = data.Points;

        var result = new ChartBuilderResult();

        if (points.Count < 3) return result;

        var xValues = points.Select(p => p.X).ToArray();
        var yValues = points.Select(p => p.Y).ToArray();

        var regression = Fit.Line(xValues, yValues);
        double slope = regression.Item2;
        double intercept = regression.Item1;

        double r = Correlation.Pearson(xValues, yValues);
        int n = points.Count;
        double t = r * Math.Sqrt((n - 2) / (1 - r * r));
        var dist = new StudentT(0, 1, n - 2);// StudentT distribution requires degreesOfFreedom > 0, which means:n>2
        double p = 2 * (1 - dist.CumulativeDistribution(Math.Abs(t)));

        double minX = xValues.Min();
        double maxX = xValues.Max();
        double cappedX = Math.Ceiling(maxX + 1);

        // Grouped series based on NrOfClicks
        var greenSeries = new ScatterSeries<ObservablePoint>
        {
            Name = "1 click",
            GeometrySize = 12,
            Fill = new SolidColorPaint(SKColors.Green),
            Stroke = null,
            Values = points
                .Where(p => p.NrOfClicks == 1)
                .Select(p => new ObservablePoint(p.X, p.Y))
                .ToList()
        };

        var orangeSeries = new ScatterSeries<ObservablePoint>
        {
            Name = "2 clicks",
            GeometrySize = 12,
            Fill = new SolidColorPaint(SKColors.Orange),
            Stroke = null,
            Values = points
                .Where(p => p.NrOfClicks == 2)
                .Select(p => new ObservablePoint(p.X, p.Y))
                .ToList()
        };

        var redSeries = new ScatterSeries<ObservablePoint>
        {
            Name = ">2 clicks",
            GeometrySize = 12,
            Fill = new SolidColorPaint(SKColors.Red),
            Stroke = null,
            Values = points
                .Where(p => p.NrOfClicks > 2)
                .Select(p => new ObservablePoint(p.X, p.Y))
                .ToList()
        };

        var regressionLine = new LineSeries<ObservablePoint>
        {
            Name = $"y = {slope:F2}x + {intercept:F2}",
            GeometrySize = 0,
            Fill = null,
            Stroke = new SolidColorPaint(SKColors.Red) { StrokeThickness = 2 },
            Values = new List<ObservablePoint>
            {
                new ObservablePoint(minX, slope * minX + intercept),
                new ObservablePoint(maxX, slope * maxX + intercept)
            }
        };

        result.Series.Add(greenSeries);
        result.Series.Add(orangeSeries);
        result.Series.Add(redSeries);
        result.Series.Add(regressionLine);

        result.CorrelationLabel = $"r = {r:F2}, p = {p:F3}";

        result.XAxis = new[]
        {
            new Axis
            {
                MinLimit = 0,
                MaxLimit = cappedX,
                Labeler = value => value.ToString("F2", CultureInfo.InvariantCulture),
                SeparatorsPaint = new SolidColorPaint(SKColors.LightGray) { StrokeThickness = 1 }
            }
        };

        result.YAxis = new[]
        {
            new Axis
            {
                MinLimit = 0,
                MaxLimit = 1,
                Labeler = value => value.ToString("F1", CultureInfo.InvariantCulture),
                SeparatorsPaint = new SolidColorPaint(SKColors.LightGray) { StrokeThickness = 1 }
            }
        };

        return result;
    }
}
