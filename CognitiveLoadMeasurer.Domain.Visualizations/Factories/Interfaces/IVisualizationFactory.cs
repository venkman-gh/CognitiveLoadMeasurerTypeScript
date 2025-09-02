using CognitiveLoadMeasurer.Domain.Visualizations.Models;

namespace CognitiveLoadMeasurer.Domain.Visualizations.Factories.Interfaces
{
    public interface IVisualizationFactory
    {
        Visualization Create(Guid id, string name, string description, VisualizationType visualizationType);
    }
}