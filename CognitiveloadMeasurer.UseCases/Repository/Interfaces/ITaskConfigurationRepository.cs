using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.Repository.Interfaces
{
    public interface ITaskConfigurationRepository
    {
        Task<OperationResult> DeleteAsync(Guid id);
        Task<OperationResult<TaskConfiguration>> GetByIdAsync(Guid id);
        Task<OperationResult<TaskConfigurationDto>> GetTaskConfigurationAsync(Guid id);
        Task<OperationResult<List<TaskConfigurationDto>>> GetByIdsAsync(List<Guid> ids);
        Task<OperationResult<List<TaskConfiguration>>> GetAllAsync();
        Task<OperationResult<List<TaskConfigurationDto>>> GetAllTaskConfigurationsAsync();
        Task<OperationResult<TaskConfiguration>> SaveAsync(TaskConfigurationDto taskConfiguration);
        Task<OperationResult> UpdateAsync(TaskConfigurationDto taskConfiguration);
    }
}
