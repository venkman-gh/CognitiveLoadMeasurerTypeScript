using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces
{
    public interface IShapeImageDtoFactory
    {
        public ShapeImageDto Create(Guid id, string fileName, byte[] data, string FileExtension);
    }
}