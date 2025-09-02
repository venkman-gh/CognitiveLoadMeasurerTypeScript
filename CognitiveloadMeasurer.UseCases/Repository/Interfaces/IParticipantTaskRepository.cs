using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Repository.Interfaces
{
    public interface IParticipantTaskRepository
    {
        Task<OperationResult> DeleteAsync(Guid id);
        Task<OperationResult<ParticipantTask>> GetByIdAsync(Guid id, bool trackChanges = true);
        Task<OperationResult<List<ParticipantTaskDto>>> GetByExperimentIdAsync(Guid experimentId);
        Task<OperationResult<ParticipantTaskDto>> GetParticipantTaskAsync(Guid id);
        Task<OperationResult<List<ParticipantTask>>> GetAllAsync();
        Task<OperationResult<ParticipantTask>> SaveAsync(ParticipantTaskDto participantTask);
        Task<OperationResult> UpdateAsync(ParticipantTaskDto participantTask);
        Task<OperationResult> AnyByParticipantExperimentIdAsync(Guid expId);

    }
}
