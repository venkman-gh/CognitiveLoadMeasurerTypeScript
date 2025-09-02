using CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;
using CognitiveLoadMeasurer.UseCases.Visualizations.Repository.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.Shared
{
    public class BuildVisualizationSelectionsUseCase : IBuildVisualizationSelectionsUseCase
    {
        private readonly IVisualizationRepository visualizationRepository;
        private readonly IVisualizationSelectionDtoFactory visualizationSelectionDtoFactory;
        private readonly ILocalAppSettings localAppSettings;

        public BuildVisualizationSelectionsUseCase(
            IVisualizationRepository visualizationRepository,
            IVisualizationSelectionDtoFactory visualizationSelectionDtoFactory,
            ILocalAppSettings localAppSettings)
        {
            this.visualizationRepository = visualizationRepository;
            this.visualizationSelectionDtoFactory = visualizationSelectionDtoFactory;
            this.localAppSettings=localAppSettings;
        }

        public async Task<List<VisualizationSelectionDto>> ExecuteAsync()
        {
            var allVisualizations = await visualizationRepository.GetAllVisualizationDtosAsync();
            var selectedIds = new HashSet<Guid>(localAppSettings.GetSelectedVisualizations());

            return allVisualizations
                .Select(dto =>
                    visualizationSelectionDtoFactory.Create(
                        Guid.NewGuid(),
                        dto,
                        selectedIds.Contains(dto.VisualizationDtoId)))
                .ToList();
        }
    }

}
