using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPreviewPage.Facade
{
    public class TaskConfigurationPreviewPageFacade : ITaskConfigurationPreviewPageFacade
    {
        private readonly IGetTaskConfigurationUseCase getTaskConfigurationUseCase;

        public TaskConfigurationPreviewPageFacade
        (
            IGetTaskConfigurationUseCase getTaskConfigurationUseCase
        )
        {
            this.getTaskConfigurationUseCase=getTaskConfigurationUseCase;
        }

        public async Task<OperationResult<TaskConfigurationDto>> GetTaskConfigurationDtoAsync(Guid id)
        {
            return await getTaskConfigurationUseCase.ExecuteAsync(id);
        }



    }
}
