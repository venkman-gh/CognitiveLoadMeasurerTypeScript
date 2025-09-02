using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.Domain.Visualizations.Models
{
    public class Visualization: BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public VisualizationType VisualizationType { get; set; }

    }

}
