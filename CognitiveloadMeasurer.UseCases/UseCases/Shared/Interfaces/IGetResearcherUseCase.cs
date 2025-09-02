using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces
{
    public interface IGetResearcherUseCase
    {
        Task<OperationResult<ResearcherDto>> ExecuteAsync(Guid id);
    }
}