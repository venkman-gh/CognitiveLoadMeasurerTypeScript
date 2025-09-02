using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage.Interfaces
{
    public interface IDeleteParticipantUseCase
    {
        Task<OperationResult> ExecuteAsync(ExperimentDto experimentDto, Guid participantId);
    }
}