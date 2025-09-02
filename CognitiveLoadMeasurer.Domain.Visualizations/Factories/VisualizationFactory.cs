using CognitiveLoadMeasurer.Domain.Visualizations.Factories.Interfaces;
using CognitiveLoadMeasurer.Domain.Visualizations.Models;

namespace CognitiveLoadMeasurer.Domain.Visualizations.Factories
{
    public class VisualizationFactory: IVisualizationFactory
    {
        public Visualization Create(Guid id, string name, string description, VisualizationType visualizationType)
        {
            return new Visualization
            {
                Id = id,
                Name = name,
                Description = description,
                VisualizationType = visualizationType
            };
        }


    }
}
