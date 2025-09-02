using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Progress;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsEyeTrackingPage
{
    public interface ICreateAggregatedGaussianHeatmapVisualizationJobUseCase
    {
        Task<OperationResult<List<VisualizationJob>>> ExecuteAsync(ExperimentDto experimentDto);
    }
}