using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Progress;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsEyeTrackingPage.Interfaces
{
    public interface ICreateVisualizationsUseCase
    {
        Task<OperationResult<List<VisualizationJob>>> BuildJobsAsync(ExperimentDto experimentDto, List<VisualizationSelectionDto> visualizationSelectionDtos);
    }
}