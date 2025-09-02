using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.UseCases.Visualizations.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Factories
{
    public class VisualizationDtoFactory : IVisualizationDtoFactory
    {
        public VisualizationDto Create(Guid id, string name, string description, VisualizationType visualizationType)
        {
            return new VisualizationDto
            {
                VisualizationDtoId = id,
                Name = name,
                Description = description,
                VisualizationType = visualizationType
            };
        }

    }

}
