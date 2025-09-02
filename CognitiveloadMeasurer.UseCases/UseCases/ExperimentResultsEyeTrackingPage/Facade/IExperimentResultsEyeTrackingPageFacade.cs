using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Progress;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsEyeTrackingPage.Facade
{
    public interface IExperimentResultsEyeTrackingPageFacade
    {
        Task<List<VisualizationSelectionDto>> GetSelectedVisualizationsAsync();
        void SaveVisualizationSelections(List<VisualizationSelectionDto> visualizationSelectionDtos);
        Task<OperationResult<List<VisualizationJob>>> BuildVisualizationJobsAsync(ExperimentDto ExperimentDto, List<VisualizationSelectionDto> visualizationSelectionDtos);
        Task<OperationResult<List<VisualizationJob>>> BuildAggregatedHeatmapVisualizationJobsAsync(ExperimentDto ExperimentDto);
        Task<OperationResult<ExperimentDto>> GetExperimentDtoAsync(Guid expId);
        event Action<VisualizationProgressReport> VisualizationProgressUpdated;
        Task<List<OperationResult>> ExecuteVisualizationBatchAsync(List<VisualizationJob> jobs);


    }
}