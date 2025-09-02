using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage.Interfaces
{
    public interface IGetExperimentParticipantsUseCase
    {
        Task<OperationResult<List<ParticipantDto>>> ExecuteAsync(ExperimentDto experimentDto);
    }
}