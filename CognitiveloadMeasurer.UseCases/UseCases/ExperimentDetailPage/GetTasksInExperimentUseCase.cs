using CognitiveloadMeasurer.UseCases.UseCases.ExperimentDetailPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentDetailPage
{
    public class GetTasksInExperimentUseCase: IGetTasksInExperimentUseCase
    {
        private readonly IExperimentTaskRepository experimentTaskRepository;

        public GetTasksInExperimentUseCase(IExperimentTaskRepository experimentTaskRepository )
        {
            this.experimentTaskRepository=experimentTaskRepository;
        }

        public async Task<OperationResult<List<ExperimentTaskDto>>> ExecuteAsync(Guid expId, bool includeTaskConfiguration)
        {
            return await experimentTaskRepository.GetByExperimentIdAsync(expId, includeTaskConfiguration);
        }
    }
}
