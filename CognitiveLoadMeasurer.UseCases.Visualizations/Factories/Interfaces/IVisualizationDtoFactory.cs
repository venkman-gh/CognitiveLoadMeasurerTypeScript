using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Factories.Interfaces
{
    public interface IVisualizationDtoFactory
    {
        VisualizationDto Create(Guid id, string name, string description, VisualizationType visualizationType);
    }
}