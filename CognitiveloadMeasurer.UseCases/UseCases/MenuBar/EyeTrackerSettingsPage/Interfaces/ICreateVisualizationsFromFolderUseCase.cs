using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;

namespace CognitiveloadMeasurer.UseCases.UseCases.MenuBar.EyeTrackerSettingsPage.Interfaces
{
    public interface ICreateVisualizationsFromFolderUseCase
    {
        Task<List<OperationResult>> ExecuteAsync(string folderPath, List<VisualizationSelectionDto> selectedVisuals);
    }

}
