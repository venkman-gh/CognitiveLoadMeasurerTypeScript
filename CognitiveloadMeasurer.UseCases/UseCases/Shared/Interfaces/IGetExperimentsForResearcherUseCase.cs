using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces
{
    public interface IGetExperimentsForResearcherUseCase
    {
        Task<OperationResult<List<ExperimentDto>>> ExecuteAsync(Guid researcherId);
    }

}
