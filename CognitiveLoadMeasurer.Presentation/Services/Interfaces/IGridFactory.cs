using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.Presentation.Services.Interfaces
{
    public interface IGridFactory
    {
        Grid CreateGrid(TaskConfigurationDto taskConfigDto, double appHeight, bool showSolution, bool drawBorder, Func<TaskConfigurationShapeImageDto, Task> onCellTapped);
    }
}
