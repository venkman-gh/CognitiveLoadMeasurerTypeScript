using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.Shared
{
    public class GetExperimentUseCase : IGetExperimentUseCase
    {
        private readonly IExperimentRepository experimentRepository;

        public GetExperimentUseCase(IExperimentRepository experimentRepository)
        {
            this.experimentRepository=experimentRepository;
        }


        public async Task<OperationResult<ExperimentDto>> ExecuteAsync(Guid id)
        {
            return await experimentRepository.GetExperimentWithExperimentTasksAsync(id);
        }

    }
}