using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;

namespace CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces
{
    public interface ISaveVisualizationSelectionsUseCase
    {
       void Execute(IEnumerable<VisualizationSelectionDto> selectionDtos);
    }
}