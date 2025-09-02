using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage.Interfaces
{
    public interface IRemoveParticipantTaskResultsUseCase
    {
        Task<OperationResult<List<Guid>>> ExecuteAsync(ExperimentDto expDto, Guid pId);
        Task<bool> HasParticipantTaskResultsAsync(ExperimentDto experimentDto, Guid participantId);
    }
}