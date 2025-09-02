using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPage.Interfaces
{
    public interface IGetSelectedShapeImagesUseCase
    {
        Task<OperationResult<List<ShapeImageDto>>> ExecuteAsync(List<Guid> ids);
    }
}