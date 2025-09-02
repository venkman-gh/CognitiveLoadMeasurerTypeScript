using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.Presentation.Services.Interfaces
{
    public interface IGridInteractionService
    {
        Task HandleCellTap(TaskConfigurationShapeImageDto TaskConfigurationShapeImageDto, Func<TaskConfigurationShapeImageDto, Task> onTapped);
    }
}