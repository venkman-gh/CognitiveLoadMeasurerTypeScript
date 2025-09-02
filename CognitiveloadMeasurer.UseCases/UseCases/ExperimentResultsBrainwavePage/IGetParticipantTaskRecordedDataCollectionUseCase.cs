using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsBrainwavePage
{
    public interface IGetParticipantTaskRecordedDataCollectionUseCase
    {
        Task<OperationResult<List<ParticipantTaskRecordedDataDto>>> ExecuteAsync(Guid expId);
    }
}