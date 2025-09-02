namespace CognitiveLoadMeasurer.Domain.Models
{
    public class TaskConfigurationShapeImage: BaseEntity
    {
        public Guid TaskConfigurationId { get; set; }
        public TaskConfiguration TaskConfiguration { get; set; }
        public Guid ShapeImageId { get; set; }
        public ShapeImage ShapeImage { get; set; }
        public double RotationSpeed { get; set; } = 0;
        public bool RotateClockwise { get; set; } = true;
        public bool UseOrbit { get; set; }
    }
}
