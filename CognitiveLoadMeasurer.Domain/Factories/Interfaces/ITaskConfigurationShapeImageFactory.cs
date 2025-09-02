using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.Domain.Factories.Interfaces
{
    public interface ITaskConfigurationShapeImageFactory
    {
        TaskConfigurationShapeImage Create(Guid taskConfigurationId, Guid shapeImageId, double rotationSpeed, bool rotateClockwise, bool useOrbit);

    }
}