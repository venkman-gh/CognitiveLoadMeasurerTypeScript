using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentDetailPage.Interfaces
{
    public interface ICloneTaskConfigurationUseCase
    {
        Task<OperationResult<TaskConfigurationDto>> ExecuteAsync(TaskConfigurationDto original);
    }

}
