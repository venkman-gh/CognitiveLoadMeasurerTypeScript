using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces
{
    public interface ISaveOrUpdateShapeImageUseCase
    {
        Task<OperationResult<ShapeImage>> UploadShapeImageAsync(string sourceFilePath, string originalFileName);
        Task<OperationResult<ShapeImage>> SaveShapeImageAsync(Guid id, string fileName, byte[] data);
        Task<OperationResult> UpdateShapeImageAsync(ShapeImageDto shapeImageDtoo);
    }
}