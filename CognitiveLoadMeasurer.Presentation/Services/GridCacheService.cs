using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.Presentation.Services
{
    public class GridCacheService : IGridCacheService
    {
        private readonly IGridFactory _gridFactory;
        private readonly Dictionary<Guid, Grid> _cache = new();

        public GridCacheService(IGridFactory gridFactory)
        {
            _gridFactory = gridFactory;
        }

        public Task<Grid> GetGridAsync(TaskConfigurationDto taskConfigDto, double appHeight, bool showSolution, bool drawBorder, Func<TaskConfigurationShapeImageDto, Task> onCellTapped)
        {
            if (_cache.TryGetValue(taskConfigDto.TaskConfigurationDtoId, out var cachedGrid))
            {
                // Ensure the cached grid is detached before reusing it.
                if (cachedGrid.Parent is Layout layout)
                {
                    layout.Children.Remove(cachedGrid);
                }
                return Task.FromResult(cachedGrid);
            }

            var grid = _gridFactory.CreateGrid(
                taskConfigDto,
                appHeight,
                showSolution,
                drawBorder,
                async (taskConfigShapeImageDto) => await onCellTapped(taskConfigShapeImageDto) 
            );

            _cache[taskConfigDto.TaskConfigurationDtoId] = grid;
            return Task.FromResult(grid);
        }

        public void InvalidateGrid(Guid taskConfigId)
        {
            _cache.Remove(taskConfigId);
        }
    }
}
