using CognitiveLoadMeasurer.Domain.Visualizations.Models;

namespace CognitiveLoadMeasurer.Domain.Visualizations.Factories.Interfaces
{
    public interface IVisualizationSelectionFactory
    {
        VisualizationSelection Create(Guid id, Guid visualizationId, Visualization visualization, bool isSelected);
        VisualizationSelection Create(Guid id, Guid visualizationId, bool isSelected);

    }
}