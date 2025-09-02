using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs.Charts;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Factories.Charts;



public class ParticipantTaskChartDataFactory : IParticipantTaskChartDataFactory
{
    public LineChartData[] CreateDurationPerTask(List<ParticipantTaskChartInputDto> input)
    {
        return input
            .GroupBy(i => i.TaskNr)
            .Select(g => new LineChartData
            {
                Series = new List<LineChartSeries>
                {
                    new LineChartSeries
                    {
                        Name = $"Task {g.Key}",
                        Points = g.Select((item, index) => new LineChartPoint
                        {
                            X = index,             
                            Y = item.DurationInSeconds 
                        }).ToList()
                    }
                }
            })
            .ToArray();
    }
}
