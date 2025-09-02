using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces
{
    public interface IGetTaskConfigurationUseCase
    {
        Task<OperationResult<TaskConfigurationDto>> ExecuteAsync(Guid taskId);
    }
}