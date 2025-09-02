using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;
using CognitiveloadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsChartsPage.Interfaces
{
    public interface IGetDataForComplexityVsDurationChartForExperimentUseCase
    {
        Task<OperationResult<ScatterChartData>> ExecuteAsync(List<ParticipantTaskFlatExportDto> results);
    }
}