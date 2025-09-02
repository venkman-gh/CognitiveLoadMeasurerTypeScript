using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs.Charts;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Factories.Charts
{
    public class ComplexityVsDurationChartFactory : IComplexityVsDurationChartFactory
    {
        public ScatterChartData Create(List<ParticipantTaskChartInputDto> input)
        {
            var points = input.Select(i => new ScatterChartPoint
            {
                X = i.DurationInSeconds,
                Y = i.ComplexityScore,
                Label = $"{i.ParticipantName} ({i.TaskNr})",
                NrOfClicks = i.NrOfClicks

            }).ToList();

            return new ScatterChartData
            {
                SeriesName = "Complexity vs Duration",
                Points = points
            };
        }
    }

}
