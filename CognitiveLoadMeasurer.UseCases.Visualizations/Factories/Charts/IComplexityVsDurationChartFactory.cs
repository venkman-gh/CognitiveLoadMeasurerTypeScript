using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs.Charts;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Factories.Charts
{
    public interface IComplexityVsDurationChartFactory
    {
        ScatterChartData Create(List<ParticipantTaskChartInputDto> input);
    }
}