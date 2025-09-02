using CognitiveLoadMeasurer.Presentation.Models.Charts;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs.Charts;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace CognitiveLoadMeasurer.Presentation.ChartBuilders
{
    public class HistogramChartBuilder : IChartBuilder<HistogramChartInputDto>
    {
        public ChartBuilderResult Build(HistogramChartInputDto dto)
        {
            var barValues = dto.Bars.Select(b => b.Count).ToList();
            int maxCount = barValues.Any() ? barValues.Max() : 1;
            double yMax = Math.Ceiling(maxCount * 1.1); // 10% margin

            var values = dto.Bars.Select(b => b.Count).ToList();         // ✅ All values (even zeros)
            var labels = dto.Bars.Select(b => b.Label).ToList();         // ✅ All labels (even empty bins)

            var series = new ColumnSeries<int>
            {
                Name = $"Task {dto.TaskNr}",
                Values = values,                    // ✅ Ensure this matches label count
                Stroke = null,
                Fill = new SolidColorPaint(SKColors.SteelBlue)
            };

            var xAxis = new Axis
            {
                Name = "Time to complete (seconds)",
                Labels = labels,
                LabelsRotation = 90,
                UnitWidth = 1,
                MinStep = 1,
                ForceStepToMin = true,
                TextSize = 14,
                LabelsPaint = new SolidColorPaint(SKColors.Black),
                SeparatorsPaint = new SolidColorPaint(SKColors.LightGray) { StrokeThickness = 1 }
            };

            var yAxis = new Axis
            {
                Name = "Participants",
                MinLimit = 0,
                MaxLimit = yMax,
                Labeler = value => value.ToString("F0"),
                SeparatorsPaint = new SolidColorPaint(SKColors.LightGray) { StrokeThickness = 1 }
            };

            return new ChartBuilderResult
            {
                Series = new List<ISeries> { series },
                XAxis = new[] { xAxis },
                YAxis = new[] { yAxis }
            };
        }
    }
}

