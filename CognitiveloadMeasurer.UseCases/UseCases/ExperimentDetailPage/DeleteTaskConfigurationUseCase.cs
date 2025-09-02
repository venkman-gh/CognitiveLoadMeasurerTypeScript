using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.ExperimentDetailPage.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.ExperimentDetailPage
{
    public class DeleteTaskConfigurationUseCase: IDeleteTaskConfigurationUseCase
    {
        private readonly ITaskConfigurationRepository taskConfigurationRepository;

        public DeleteTaskConfigurationUseCase(ITaskConfigurationRepository taskConfigurationRepository)
        {
            this.taskConfigurationRepository=taskConfigurationRepository;
        }

        public async Task<OperationResult> ExecuteAsync(Guid taskId)
        {
            return await taskConfigurationRepository.DeleteAsync(taskId);
        }


    }
}
