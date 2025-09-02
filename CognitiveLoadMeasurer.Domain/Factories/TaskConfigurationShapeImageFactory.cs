using CognitiveLoadMeasurer.Domain.Factories.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.Domain.Factories
{
    public class TaskConfigurationShapeImageFactory : ITaskConfigurationShapeImageFactory
    {
        public TaskConfigurationShapeImage Create(Guid taskConfigurationId, Guid shapeImageId,  double rotationSpeed, bool rotateClockwise, bool useOrbit)
        {
            return new TaskConfigurationShapeImage
            {
                // Generate a new unique identifier for this join entity.
                Id = Guid.NewGuid(),
                TaskConfigurationId = taskConfigurationId,
                ShapeImageId = shapeImageId,
                RotationSpeed  = rotationSpeed,
                RotateClockwise =  rotateClockwise,
                UseOrbit = useOrbit,
            };
        }
    }
}
