using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage.Interfaces
{
    public interface IDeleteShapeImageUseCase
    {
        Task<OperationResult> IsShapeImageReferencedAsync(Guid shapeImageId);
        Task ExecuteAsync(Guid shapeImageId);
    }
}