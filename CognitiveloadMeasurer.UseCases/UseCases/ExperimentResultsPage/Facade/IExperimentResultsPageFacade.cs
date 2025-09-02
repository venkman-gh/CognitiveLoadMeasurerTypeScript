using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsPage.Facade
{
    public interface IExperimentResultsPageFacade
    {
        Task<OperationResult<ExperimentDto>> GetExperimentAsync(Guid expId);
    }
}