using CognitiveloadMeasurer.UseCases.UseCases.MenuBar.EyeTrackerSettingsPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Factories.Interfaces;
using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.UseCases.Services;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;

namespace CognitiveloadMeasurer.UseCases.UseCases.MenuBar.EyeTrackerSettingsPage
{
    public class CreateVisualizationsFromFolderUseCase : ICreateVisualizationsFromFolderUseCase
    {
        private readonly IFileDirectoryManager fileDirectoryManager;
        private readonly IVisualizationCoordinator visualizationCoordinator;
        private readonly IVisualizationFactory visualizationFactory;

        public CreateVisualizationsFromFolderUseCase(
            IFileDirectoryManager fileDirectoryManager,
            IVisualizationCoordinator visualizationCoordinator,
            IVisualizationFactory visualizationFactory
            )
        {
            this.fileDirectoryManager = fileDirectoryManager;
            this.visualizationCoordinator = visualizationCoordinator;
            this.visualizationFactory=visualizationFactory;
        }

        public async Task<List<OperationResult>> ExecuteAsync(string folderPath, List<VisualizationSelectionDto> selectedVisuals)
        {
            var results = new List<OperationResult>();
            var imagePath = fileDirectoryManager.GetImageFilePath(folderPath);

            foreach (var selectedVisual in selectedVisuals)
            {
                if (selectedVisual == null || !selectedVisual.IsSelected)
                    continue;

                Visualization vis = visualizationFactory.Create(selectedVisual.VisualizationDto.VisualizationDtoId, selectedVisual.VisualizationDto.Name, selectedVisual.VisualizationDto.Description, selectedVisual.VisualizationDto.VisualizationType);
                var result = await visualizationCoordinator.CreateVisualizationAsync(
                    folderPath,
                    imagePath,
                    folderPath,
                    vis);

                results.Add(result);
            }

            return results;
        }
    }
}

