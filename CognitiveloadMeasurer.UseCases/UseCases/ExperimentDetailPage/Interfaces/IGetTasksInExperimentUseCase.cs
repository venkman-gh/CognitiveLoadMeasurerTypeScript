using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentDetailPage.Interfaces
{
    public interface IGetTasksInExperimentUseCase
    {
        Task<OperationResult<List<ExperimentTaskDto>>> ExecuteAsync(Guid expId, bool includeTaskConfiguration);
    }
}