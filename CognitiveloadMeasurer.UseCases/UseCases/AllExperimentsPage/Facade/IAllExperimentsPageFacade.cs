using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.UseCases.AllExperimentsPage.Facade
{
    public interface IAllExperimentsPageFacade
    {
        Task<OperationResult<List<ExperimentDto>>> GetExperimentsForResearcherAsync(Guid resId);
        Task<OperationResult<ResearcherDto>> GetResearcherAsync(Guid resId);
        Task<OperationResult> SaveExperimentAsync(ExperimentDto expDto);
        Task<OperationResult> DeleteExperimentAsync(ExperimentDto expDto);
        ExperimentDto CreateEmptyExperiment(Guid createdBy);

    }
}