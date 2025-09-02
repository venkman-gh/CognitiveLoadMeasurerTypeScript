using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs.Charts;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Factories.Charts
{
    public interface IParticipantTaskChartDataFactory
    {
        LineChartData[] CreateDurationPerTask(List<ParticipantTaskChartInputDto> input);
    }
}