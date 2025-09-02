using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsPage.Facade
{
    public class ExperimentResultsPageFacade: IExperimentResultsPageFacade
    {
        private readonly IGetExperimentUseCase getExperimentUseCase;

        public ExperimentResultsPageFacade(IGetExperimentUseCase getExperimentUseCase)
        {
            this.getExperimentUseCase=getExperimentUseCase;
        }

        public async Task<OperationResult<ExperimentDto>> GetExperimentAsync(Guid expId)
        {
            return await getExperimentUseCase.ExecuteAsync(expId);
        }
    }
}
