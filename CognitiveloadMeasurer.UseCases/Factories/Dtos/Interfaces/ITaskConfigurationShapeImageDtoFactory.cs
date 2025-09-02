using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces
{
    public interface ITaskConfigurationShapeImageDtoFactory
    {
        TaskConfigurationShapeImageDto Create(Guid taskConfigurationId, ShapeImageDto shapeImageDto, double rotationSpeed, bool rotateClockWise, bool useOrbit, TaskConfigurationDto taskConfigurationDto);
    }
}
