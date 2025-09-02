using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Factories.Interfaces
{
    public interface IVisualizationSelectionDtoFactory
    {
        Task<VisualizationSelectionDto> CreateAsync(Guid id, Guid visualizationId, bool isSelected);
        VisualizationSelectionDto Create(Guid id, VisualizationDto visualization, bool isSelected);

    }
}