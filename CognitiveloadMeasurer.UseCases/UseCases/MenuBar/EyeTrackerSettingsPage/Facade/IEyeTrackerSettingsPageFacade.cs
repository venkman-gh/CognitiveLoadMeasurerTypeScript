using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;

namespace CognitiveloadMeasurer.UseCases.UseCases.MenuBar.EyeTrackerSettingsPage.Facade
{
    public interface IEyeTrackerSettingsPageFacade
    {
        Task<List<VisualizationSelectionDto>> GetSelectedVisualizationsAsync();
        void SaveVisualizationSelections(List<VisualizationSelectionDto> visualizationSelectionDtos);
        Task<List<OperationResult>> CreateVisualizationsFromJson(string folderPath, List<VisualizationSelectionDto> selectedVisualizations, bool recreateFixationsJson);
    }
}