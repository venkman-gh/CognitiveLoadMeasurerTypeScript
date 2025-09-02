using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.Presentation.Services.Interfaces
{
    public interface IGridCacheService
    {
        Task<Grid> GetGridAsync(TaskConfigurationDto taskConfigDto, double appHeight, bool showSolution, bool drawBorder, Func<TaskConfigurationShapeImageDto, Task> onCellTapped);
        void InvalidateGrid(Guid taskConfigId);
    }
}