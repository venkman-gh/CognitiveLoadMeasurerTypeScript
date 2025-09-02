using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPreviewPage.Facade
{
    public interface ITaskConfigurationPreviewPageFacade
    {
        /// <summary>
        /// Loads all data needed for the participant task.
        /// </summary>
        Task<OperationResult<TaskConfigurationDto>> GetTaskConfigurationDtoAsync(Guid id);
        //List<ShapeImageDto> GenerateGridListWithShapeImageDtos(TaskConfigurationDto taskConfigurationDto);
    

    }
}
