using CognitiveloadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs.Charts;

namespace CognitiveloadMeasurer.UseCases.Mappers
{
    public static class HistogramChartMapper
    {
        public static List<HistogramChartData> ToHistogramDataPerTaskWithBins(
           this List<ParticipantTaskFlatExportDto> exports,
           List<HistogramBin> bins)
        {
            return exports
                .GroupBy(e => e.TaskNr)
                .Select(group =>
                {
                    var durations = group.Select(e => e.Duration.TotalSeconds).ToList();

                    var bars = bins.Select(bin =>
                    {
                        int count = durations.Count(d => d >= bin.Start && d < bin.End);
                        return new HistogramBar
                        {
                            Label = bin.Label,
                            RangeStart = bin.Start,
                            RangeEnd = bin.End,
                            Count = count
                        };
                    }).ToList();

                    return new HistogramChartData
                    {
                        TaskNr = group.Key,
                        Bars = bars
                    };
                }).ToList();
        }

        public static HistogramChartData ToCombinedHistogramWithBins(this List<ParticipantTaskFlatExportDto> exports, List<HistogramBin> bins,  string label = "All Tasks")
        {
            var durations = exports.Select(e => e.Duration.TotalSeconds).ToList();

            var bars = bins.Select(bin =>
            {
                int count = durations.Count(d => d >= bin.Start && d < bin.End);
                return new HistogramBar
                {
                    Label = bin.Label,
                    RangeStart = bin.Start,
                    RangeEnd = bin.End,
                    Count = count
                };
            }).ToList();

            return new HistogramChartData
            {
                TaskNr = label, 
                Bars = bars
            };
        }


        public static List<HistogramChartInputDto> ToDtos(this List<HistogramChartData> domainData)
        {
            return domainData.Select(d => new HistogramChartInputDto
            {
                TaskNr = d.TaskNr,
                Bars = d.Bars.Select(b => new HistogramBarDto
                {
                    Label = b.Label,
                    RangeStart = b.RangeStart,
                    RangeEnd = b.RangeEnd,
                    Count = b.Count
                }).ToList()
            }).ToList();
        }
    }

}
