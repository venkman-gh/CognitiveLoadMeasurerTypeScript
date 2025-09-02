using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.UseCases.ExperimentDetailPage.Interfaces
{
    public interface IUpdateExperimentUseCase
    {
         Task<OperationResult> ExecuteAsync(ExperimentDto experiment);
    }
}