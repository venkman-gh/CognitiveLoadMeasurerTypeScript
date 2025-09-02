using CognitiveLoadMeasurer.Presentation.Views;

namespace CognitiveLoadMeasurer.Presentation.Services.Interfaces
{
    public interface IPageCacheService
    {
        /// <summary>
        /// Retrieves a preloaded page for the given TaskConfigurationDtoId.
        /// If the page is already cached, it returns the cached instance;
        /// otherwise, it creates, preloads, caches, and returns a new page.
        /// </summary>
        /// <param name="taskId">The ID of the TaskConfigurationDto</param>
        /// <param name="usableAppHeight">The available height for grid calculation</param>
        /// <returns>The preloaded page.</returns>
        Task<ParticipantTaskPage> GetParticipantTaskPageAsync(Guid taskId, double appHeight);
        Task<TaskConfigurationPreviewPage> GetTaskConfigurationPreviewPageAsync(Guid taskId, double usableAppHeight);
        void InvalidatePage(Guid taskConfigId);

    }
}