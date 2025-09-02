using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos
{
    public class TaskConfigurationShapeImageDtoFactory: ITaskConfigurationShapeImageDtoFactory
    { // TaskConfigurationdto can be null because it will introduce circular dependency in TaskConfigurationDtoFactory. We set this later
        public TaskConfigurationShapeImageDto Create(Guid taskConfigurationId, ShapeImageDto shapeImageDto, double rotationSpeed, bool rotateClockWise, bool useOrbit, TaskConfigurationDto taskConfigurationDto = null)
        {
            return new TaskConfigurationShapeImageDto
            {
                TaskConfigurationShapeImageDtoId = Guid.NewGuid(),
                TaskConfigurationDtoId = taskConfigurationId,
                ShapeImageDtoId = shapeImageDto.ShapeImageDtoId,
                ShapeImageDto = shapeImageDto,
                TaskConfigurationDto = null, // ✅ prevent EF tracking conflicts
                RotationSpeed = rotationSpeed,
                RotateClockwise = rotateClockWise,
                UseOrbit = useOrbit
            };
        }
    }
}
