using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.ExperimentDetailPage.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.UseCases.ExperimentDetailPage
{
    public class UpdateExperimentUseCase: IUpdateExperimentUseCase
    {
        private readonly IExperimentRepository experimentRepository;

        public UpdateExperimentUseCase(IExperimentRepository experimentRepository)
        {
            this.experimentRepository=experimentRepository;
        }

        public async Task<OperationResult> ExecuteAsync(ExperimentDto experiment)
        {
            return await experimentRepository.UpdateAsync(experiment);
        }

    }
}
