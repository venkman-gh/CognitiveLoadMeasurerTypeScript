using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;

namespace CognitiveLoadMeasurer.UseCases.Mappers;

public static class PowerBandsChartMapper
{
    /// <summary>
    /// Converts a list of PowerBandsSample into LineChartData
    /// with one LineChartSeries per channel/band key (e.g., "AF3/theta").
    /// </summary>
    public static LineChartData ToLineChartData(this List<PowerBandsSample> samples)
    {
        var seriesDict = new Dictionary<string, LineChartSeries>();

        foreach (var sample in samples)
        {
            double x = sample.Timestamp;

            foreach (var kv in sample.Bands)
            {
                string label = kv.Key;
                double y = kv.Value;

                if (!seriesDict.TryGetValue(label, out var series))
                {
                    series = new LineChartSeries
                    {
                        Name = label,
                        Points = new List<LineChartPoint>()
                    };
                    seriesDict[label] = series;
                }

                series.Points.Add(new LineChartPoint { X = x, Y = y });
            }
        }

        return new LineChartData
        {
            Series = seriesDict.Values.ToList()
        };
    }
}
