using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Repository.Interfaces
{
    public interface IExperimentTaskRepository
    {
        Task<OperationResult<ExperimentTask>> GetByIdAsync(Guid id, bool trackChanges = true);
        Task<OperationResult<List<ExperimentTaskDto>>> GetByExperimentIdAsync(Guid expId, bool loadFull = false);
        Task<OperationResult<List<ExperimentTask>>> GetAllAsync();
        Task<OperationResult<ExperimentTaskDto>> GetExperimentTaskAsync(Guid id, bool loadTaskConfiguration = false);
        Task<OperationResult<ExperimentTask>> SaveAsync(ExperimentTaskDto experimentTask);
        Task<OperationResult> UpdateAsync(ExperimentTaskDto experimentTask);
        Task<OperationResult> DeleteAsync(Guid id);
    }
}
