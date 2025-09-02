using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;

namespace CognitiveLoadMeasurer.Presentation.Services
{
    public class InvalidateCacheHelper: IInvalidateCacheHelper
    {
        private readonly IGridCacheService gridCacheService;
        private readonly IPageCacheService pageCacheService;
        private readonly ITaskConfigurationRepository taskConfigurationRepository;

        public InvalidateCacheHelper(IGridCacheService gridCacheService, IPageCacheService pageCacheService, ITaskConfigurationRepository taskConfigurationRepository)
        {
            this.gridCacheService=gridCacheService;
            this.pageCacheService=pageCacheService;
            this.taskConfigurationRepository=taskConfigurationRepository;
        }


        public void InvalidateCacheByTaskConfigId(Guid taskconfigId)
        {
            gridCacheService.InvalidateGrid(taskconfigId);
            pageCacheService.InvalidatePage(taskconfigId);
        }

        public async Task InvalidateCacheByShapeImageIdAsync(Guid shapeImageId)
        {
            var allTasks = await taskConfigurationRepository.GetAllAsync();
            var shapeImageOccursOnTasks = allTasks.Data.Where(tc =>
                tc.SolutionShapeImageId == shapeImageId ||
                tc.TaskConfigurationShapeImages.Any(tsi => tsi.Id == shapeImageId)
                );
            GridFactory.ClearImageCache(shapeImageId);

            if (shapeImageOccursOnTasks != null && shapeImageOccursOnTasks.Any())
            {
                foreach (var task in shapeImageOccursOnTasks)
                {
                    gridCacheService.InvalidateGrid(task.Id);
                    pageCacheService.InvalidatePage(task.Id);
                }
            }

        }


    }
}
