using CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;

namespace CognitiveloadMeasurer.UseCases.UseCases.Shared
{
    public class SaveVisualizationSelectionsUseCase : ISaveVisualizationSelectionsUseCase
    {
        private readonly ILocalAppSettings localAppSettings;

        public SaveVisualizationSelectionsUseCase(ILocalAppSettings localAppSettings)
        {
            this.localAppSettings=localAppSettings;
        }

        public void Execute(IEnumerable<VisualizationSelectionDto> selectionDtos)
        {
            var selectedIds = selectionDtos
                .Where(dto => dto.IsSelected)
                .Select(dto => dto.VisualizationDto.VisualizationDtoId)
                .ToList();

            localAppSettings.SaveSelectedVisualizations(selectedIds);

        }
    }
}
