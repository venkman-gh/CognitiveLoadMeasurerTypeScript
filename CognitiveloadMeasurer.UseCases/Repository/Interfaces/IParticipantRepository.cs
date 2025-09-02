using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Repository.Interfaces
{
    public interface IParticipantRepository
    {
        Task<OperationResult> DeleteAsync(Guid id);
        Task<OperationResult<Participant>> GetByIdAsync(Guid id);
        Task<OperationResult<ParticipantDto>> GetParticipantByIdAsync(Guid id);
        Task<OperationResult<List<ParticipantDto>>> GetAllParticipantsByExperimentAsync(ExperimentDto expDto);
        Task<OperationResult<List<ParticipantDto>>> GetByIdsAsync(List<Guid> ids);
        Task<OperationResult<List<ParticipantDto>>> GetAllParticipantsAsync();
        Task<OperationResult<List<Participant>>> GetAllAsync();
        Task<OperationResult<Participant>> SaveAsync(ParticipantDto participant);
        Task<OperationResult> UpdateAsync(ParticipantDto participant);
    }
}
