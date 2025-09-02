using CognitiveLoadMeasurer.Domain.Visualizations.Models;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs
{
    public class VisualizationDto
    {
        public Guid VisualizationDtoId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public VisualizationType VisualizationType { get; set; }

    }



}
