using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPage.Interfaces
{
    public interface IGetSolutionShapeImageUseCase
    {
        Task<OperationResult<ShapeImageDto>> ExecuteAsync(Guid id);
    }
}