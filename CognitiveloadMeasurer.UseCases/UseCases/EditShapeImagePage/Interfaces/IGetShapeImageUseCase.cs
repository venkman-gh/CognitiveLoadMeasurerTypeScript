using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.UseCases.EditShapeImagePage.Interfaces
{
    public interface IGetShapeImageUseCase
    {
        Task<OperationResult<ShapeImageDto>> ExecuteAsync(Guid id);
    }
}
