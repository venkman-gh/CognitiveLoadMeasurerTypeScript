using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage.Facade
{
    public interface IAllParticipantsPageFacade
    {
        Task<OperationResult<ExperimentDto>> GetExperimentAsync(Guid expId);
        ParticipantDto CreateNewParticipant();
        Task<OperationResult<List<ParticipantDto>>> GetExperimentParticipants(ExperimentDto experimentDto);
        Task<OperationResult> SaveNewParticipantAsync(string participantName, ExperimentDto expDto);
        void SetParticipantFolderName(string name);
        Task<OperationResult> DeleteParticipantAsync(ExperimentDto experimentDto, Guid participantId);
        Task<OperationResult<List<Guid>>> RemoveParticipantTaskResultsAsync(ExperimentDto expDto, Guid pId);
        Task<bool> HasParticipantTaskResultsAsync(ExperimentDto experimentDto, Guid participantId);
    }
}