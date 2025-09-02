using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.Repository.Interfaces
{
    public interface ITaskConfigurationShapeImageRepository
    {
        Task<OperationResult<List<TaskConfigurationShapeImage>>> GetAllAsync();
        Task<OperationResult<TaskConfigurationShapeImage?>> GetByIdAsync(Guid id);
        Task<OperationResult<TaskConfigurationShapeImage>> SaveAsync(TaskConfigurationShapeImageDto dto);
        Task<OperationResult> UpdateAsync(TaskConfigurationShapeImageDto dto);
        Task<OperationResult> DeleteAsync(Guid id);
    }
}
