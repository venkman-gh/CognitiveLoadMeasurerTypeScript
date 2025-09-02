using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.UseCases.Shared
{
    public interface IGetExperimentUseCase
    {
        Task<OperationResult<ExperimentDto>> ExecuteAsync(Guid id);
    }
}