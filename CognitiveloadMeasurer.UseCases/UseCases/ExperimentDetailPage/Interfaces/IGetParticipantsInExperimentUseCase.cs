using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentDetailPage.Interfaces
{
    public interface IGetParticipantsInExperimentUseCase
    {
        Task<OperationResult<List<ParticipantExperiment>>> ExecuteAsync(Guid expId);
    }
}