using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage.Interfaces
{
    public interface ISaveNewParticipantUseCase
    {
        Task<OperationResult> ExecuteAsync(string participantName, ExperimentDto expDto);
    }
}