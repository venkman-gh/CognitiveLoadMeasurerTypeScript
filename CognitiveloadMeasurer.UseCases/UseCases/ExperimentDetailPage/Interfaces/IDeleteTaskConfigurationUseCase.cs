using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.UseCases.ExperimentDetailPage.Interfaces
{
    public interface IDeleteTaskConfigurationUseCase
    {
        Task<OperationResult> ExecuteAsync(Guid taskId);
    }
}