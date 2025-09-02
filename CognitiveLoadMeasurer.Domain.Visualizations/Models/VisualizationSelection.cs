using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.Domain.Visualizations.Models
{
    public class VisualizationSelection: BaseEntity
    {
        //public Guid VisualizationSelectionId { get; set; }
        public Guid VisualizationId { get; set; }
        public Visualization Visualization { get; set; } // Navigation property
        public bool IsSelected { get; set; }
    }

}
