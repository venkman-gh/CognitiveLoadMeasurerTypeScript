using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces
{
    public interface IGetParticipantUseCase
    {
        Task<OperationResult<ParticipantDto>> ExecuteAsync(Guid pId);
    }
}