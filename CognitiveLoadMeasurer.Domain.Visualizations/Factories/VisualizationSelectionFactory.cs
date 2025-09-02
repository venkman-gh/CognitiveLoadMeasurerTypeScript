using CognitiveLoadMeasurer.Domain.Visualizations.Factories.Interfaces;
using CognitiveLoadMeasurer.Domain.Visualizations.Models;

namespace CognitiveLoadMeasurer.Domain.Visualizations.Factories
{
    public class VisualizationSelectionFactory : IVisualizationSelectionFactory
    {
        public VisualizationSelection Create(Guid id, Guid visualizationId, Visualization visualization, bool isSelected)
        {
            return new VisualizationSelection
            {
                Id = id,
                VisualizationId = visualizationId,
                Visualization = visualization,
                IsSelected = isSelected
            };
        }

        public VisualizationSelection Create(Guid id, Guid visualizationId, bool isSelected)
        {
            return new VisualizationSelection
            {
                Id = id,
                VisualizationId = visualizationId,
                IsSelected = isSelected
            };
        }
    }
}
