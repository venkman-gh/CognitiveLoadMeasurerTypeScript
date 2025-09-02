using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.Presentation.Views;

namespace CognitiveLoadMeasurer.Presentation.Services
{

    public class PageCacheService : IPageCacheService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly Dictionary<Guid, ParticipantTaskPage> _taskConfigPageCache = new();
        private readonly Dictionary<Guid, TaskConfigurationPreviewPage> _taskConfigPreviewPageCache = new();

        public PageCacheService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task<ParticipantTaskPage> GetParticipantTaskPageAsync(Guid taskId, double usableAppHeight)
        {
            if (_taskConfigPageCache.TryGetValue(taskId, out var cachedPage))
            {
                // Detach if necessary.
                if (cachedPage.Parent is Layout parent)
                {
                    parent.Children.Remove(cachedPage);
                }
                return cachedPage;
            }

            var newPage = _serviceProvider.GetRequiredService<ParticipantTaskPage>();
            newPage.ViewModel.TaskConfigurationId = taskId;
            //await newPage.ViewModel.LoadMethodsAsync();
            await newPage.ViewModel.PreloadGridAsync(usableAppHeight); // Preload heavy UI parts if needed.

            _taskConfigPageCache[taskId] = newPage;
            return newPage;
        }

        public async Task<TaskConfigurationPreviewPage> GetTaskConfigurationPreviewPageAsync(Guid taskId, double appHeight)
        {
            if (_taskConfigPreviewPageCache.TryGetValue(taskId, out var cachedPage))
            {
                // Detach if necessary.
                if (cachedPage.Parent is Layout parent)
                {
                    parent.Children.Remove(cachedPage);
                }
                return cachedPage;
            }

            var newPage = _serviceProvider.GetRequiredService<TaskConfigurationPreviewPage>();
            newPage.ViewModel.TaskConfigurationId = taskId;
           // await newPage.ViewModel.LoadNewTaskAsync();
            await newPage.PreloadGridAsync(appHeight); // Preload heavy UI parts if needed.

            _taskConfigPreviewPageCache[taskId] = newPage;
            return newPage;
        }

        public void InvalidatePage(Guid taskConfigId)
        {
            _taskConfigPageCache.Remove(taskConfigId);
            _taskConfigPreviewPageCache.Remove(taskConfigId);
        }
    }

}