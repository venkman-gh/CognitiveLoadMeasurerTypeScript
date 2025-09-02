namespace CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs
{
    public class VisualizationSelectionDto
    {
        public Guid VisualizationSelectionDtoId { get; set; }
        public Guid VisualizationDtoId { get; set; }
        public VisualizationDto VisualizationDto { get; set; } // Navigation property
        public bool IsSelected { get; set; }
    }
}
