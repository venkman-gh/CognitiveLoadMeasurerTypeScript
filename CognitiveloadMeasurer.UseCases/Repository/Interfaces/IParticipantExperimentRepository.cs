using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Repository.Interfaces
{
    public interface IParticipantExperimentRepository
    {
        Task<OperationResult<List<ParticipantExperiment>>> GetAllAsync();
        Task<OperationResult<List<ParticipantExperiment>>> GetByExperimentIdAsync(Guid expId);
        Task<OperationResult<ParticipantExperiment>> GetByIdAsync(Guid id, bool trackChanges = true);
        Task<OperationResult<ParticipantExperiment?>> GetByIdWithCoreRelationsAsync(Guid id, bool trackChanges = false);
        Task<OperationResult<ParticipantExperimentDto>> GetParticipantExperimentAsync(Guid id);
        Task<OperationResult<ParticipantExperimentDto>> GetParticipantExperimentWithCoreRelationsAsync(Guid id);
        Task<OperationResult<ParticipantExperiment>> SaveAsync(ParticipantExperimentDto participantExperimentDto);
        Task<OperationResult> UpdateAsync(ParticipantExperimentDto dto);
        Task<OperationResult> DeleteAsync(Guid id);



    }
}
