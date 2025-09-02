using CognitiveLoadMeasurer.UseCases.Visualizations.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;
using CognitiveLoadMeasurer.UseCases.Visualizations.Repository.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Factories
{
    public class VisualizationSelectionDtoFactory : IVisualizationSelectionDtoFactory
    {
        private readonly IVisualizationDtoFactory visualizationDtoFactory;
        private readonly IVisualizationRepository visualizationRepository;

        public VisualizationSelectionDtoFactory(IVisualizationDtoFactory visualizationDtoFactory, IVisualizationRepository visualizationRepository)
        {
            this.visualizationDtoFactory=visualizationDtoFactory;
            this.visualizationRepository=visualizationRepository;
        }
        public async Task<VisualizationSelectionDto> CreateAsync(Guid id, Guid visualizationId, bool isSelected)
        {
            var visDto = await visualizationRepository.GetVisualizationDtoByIdAsync(visualizationId);
            if (visDto == null)
            {
                throw new InvalidOperationException($"Visualization with ID {visualizationId} was not found.");
            }
            return Create(id, visDto, isSelected);
        }

        public VisualizationSelectionDto Create(Guid id, VisualizationDto visualization, bool isSelected)
        {
            return new VisualizationSelectionDto
            {
                VisualizationSelectionDtoId = id,
                VisualizationDtoId = visualization.VisualizationDtoId,
                VisualizationDto = visualization,
                IsSelected = isSelected
            };
        }

    }

}
