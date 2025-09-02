using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.Repository.Interfaces
{
    public interface IParticipantTaskRecordedDataRepository
    {

        Task<OperationResult<ParticipantTaskRecordedData>> GetByIdAsync(Guid participantTaskId, bool trackChanges = true);
        Task<OperationResult<ParticipantTaskRecordedDataDto>> GetParticipantTaskRecordedDataByIdAsync(Guid ptRecDataId, bool trackChanges = false);
        Task<OperationResult<ParticipantTaskRecordedData>> SaveAsync(ParticipantTaskRecordedDataDto dto);
        Task<OperationResult<List<ParticipantTaskRecordedData>>> GetByParticipantIdsAsync(List<Guid> participantIds, bool trackChanges = false);
        Task<OperationResult<bool>> UpdateAsync(ParticipantTaskRecordedDataDto dto);
        Task<OperationResult<bool>> DeleteAsync(Guid id);
        Task<OperationResult<List<ParticipantTaskRecordedDataDto>>> GetAllParticipantTaskRecordedDataByPartTaskIdAsync(Guid partTaskId);
    }
}
