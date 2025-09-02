using CognitiveloadMeasurer.UseCases.UseCases.MenuBar.EyeTrackerSettingsPage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;

namespace CognitiveloadMeasurer.UseCases.UseCases.MenuBar.EyeTrackerSettingsPage.Facade
{
    public class EyeTrackerSettingsPageFacade: IEyeTrackerSettingsPageFacade
    {
        private readonly IBuildVisualizationSelectionsUseCase buildVisualizationSelectionsUseCase;
        private readonly ICreateVisualizationsFromFolderUseCase createVisualizationsFromFolderUseCase;
        private readonly ICalculateFixationsUseCase calculateFixationsUseCase;
        private readonly ISaveVisualizationSelectionsUseCase saveVisualizationSelectionsUseCase;

        public EyeTrackerSettingsPageFacade(
            IBuildVisualizationSelectionsUseCase buildVisualizationSelectionsUseCase,
            ICreateVisualizationsFromFolderUseCase createVisualizationsFromFolderUseCase,
            ICalculateFixationsUseCase calculateFixationsUseCase,
            ISaveVisualizationSelectionsUseCase saveVisualizationSelectionsUseCase
            )
        {
            this.buildVisualizationSelectionsUseCase=buildVisualizationSelectionsUseCase;
            this.createVisualizationsFromFolderUseCase=createVisualizationsFromFolderUseCase;
            this.calculateFixationsUseCase=calculateFixationsUseCase;
            this.saveVisualizationSelectionsUseCase=saveVisualizationSelectionsUseCase;
        }

        public async Task<List<VisualizationSelectionDto>> GetSelectedVisualizationsAsync()
        {
           return await buildVisualizationSelectionsUseCase.ExecuteAsync();
        }

        public void SaveVisualizationSelections(List<VisualizationSelectionDto> visualizationSelectionDtos)
        {
            saveVisualizationSelectionsUseCase.Execute(visualizationSelectionDtos);
        }

        public async Task<List<OperationResult>> CreateVisualizationsFromJson(string folderPath, List<VisualizationSelectionDto> selectedVisualizations, bool recreateFixationsJson)
        {
            var results = new List<OperationResult>();

            if (recreateFixationsJson)
            {
                var fixationsResult = await CalculateFixationsFromGazeEventDataArgsOnDisk(folderPath);
                results.Add(fixationsResult);
            }

            var visualizationResults = await createVisualizationsFromFolderUseCase.ExecuteAsync(folderPath, selectedVisualizations);
            results.AddRange(visualizationResults);

            return results;
        }

        private async Task<OperationResult> CalculateFixationsFromGazeEventDataArgsOnDisk(string folderPath)
        {
            return await calculateFixationsUseCase.ExecuteAsync(folderPath);
        }

    }
}
