using CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.Shared
{
    public class GetExperimentsForResearcherUseCase : IGetExperimentsForResearcherUseCase
    {
        private readonly IExperimentRepository experimentRepository;
        private readonly IExperimentDtoFactory experimentDtoFactory;

        public GetExperimentsForResearcherUseCase(
            IExperimentRepository experimentRepository,
            IExperimentDtoFactory experimentDtoFactory)
        {
            this.experimentRepository = experimentRepository;
            this.experimentDtoFactory=experimentDtoFactory;
        }

        public async Task<OperationResult<List<ExperimentDto>>> ExecuteAsync(Guid researcherId)
        {
            var experiments = await experimentRepository.GetAllWithCoreRelationsAsync(researcherId);
            if (!experiments.Success)
                return OperationResult<List<ExperimentDto>>.FailureResult(experiments.Message);

            List<ExperimentDto> experimentDtos = new List<ExperimentDto>();
            foreach (var exp in experiments.Data)
            {
                var expDto = experimentDtoFactory.CreateCore(exp);
                experimentDtos.Add(expDto);
            }

            return OperationResult<List<ExperimentDto>>.SuccessResult(experimentDtos);
        }
    }

}
