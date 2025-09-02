namespace CognitiveLoadMeasurer.UseCases.Models.Dtos
{
    public class TaskConfigurationShapeImageDto
    {
        public Guid TaskConfigurationShapeImageDtoId {get; set;}
        public Guid TaskConfigurationDtoId { get; set; }
        public TaskConfigurationDto TaskConfigurationDto { get; set; }
        public Guid ShapeImageDtoId { get; set; }
        public ShapeImageDto ShapeImageDto { get; set; }

        public bool IsSolution
        {
            get
            {
                return TaskConfigurationDto?.SolutionShapeImageDto != null
                    && TaskConfigurationDto.SolutionShapeImageDto.ShapeImageDtoId == ShapeImageDtoId;
            }
        }

        public double RotationSpeed { get; set; } = 0;
        public bool RotateClockwise { get; set; } = true;
        public bool UseOrbit { get; set; }
    }

}
