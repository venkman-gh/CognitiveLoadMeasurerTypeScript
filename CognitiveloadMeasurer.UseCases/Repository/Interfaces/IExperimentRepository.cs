using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.Repository.Interfaces
{
    public interface IExperimentRepository
    {
        Task<OperationResult<List<Experiment>>> GetAllBasicAsync(Guid researcherId, bool trackChanges = false);
        Task<OperationResult<List<Experiment>>> GetAllWithCoreRelationsAsync(Guid researcherId, bool trackChanges = false);
        Task<OperationResult<List<Experiment>>> GetAllFullAsync(Guid researcherId, bool trackChanges = false);
        Task<OperationResult<Experiment>> GetByIdBasicAsync(Guid id, bool trackChanges = false);
        Task<OperationResult<Experiment>> GetByIdWithCoreRelationsAsync(Guid id, bool trackChanges = false);
        Task<OperationResult<Experiment>> GetByIdFullAsync(Guid id, bool trackChanges = false);

        Task<OperationResult<ExperimentDto>> GetExperimentWithExperimentTasksAsync(Guid id);
        Task<OperationResult<Experiment>> SaveAsync(ExperimentDto experiment);
        Task<OperationResult> UpdateAsync(ExperimentDto experiment);
        Task<OperationResult> DeleteAsync(Guid id);

    }
}
