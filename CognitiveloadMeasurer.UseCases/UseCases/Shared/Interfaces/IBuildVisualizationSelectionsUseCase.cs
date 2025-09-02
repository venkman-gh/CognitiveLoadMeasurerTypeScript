using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;

namespace CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces
{
    public interface IBuildVisualizationSelectionsUseCase
    {
        Task<List<VisualizationSelectionDto>> ExecuteAsync();
    }

}
