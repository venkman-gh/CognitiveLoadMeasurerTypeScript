using System;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using Microsoft.Maui.Controls;

namespace CognitiveLoadMeasurer.Presentation.Services
{
    //public class CachedParticipantTaskPageRoute : RouteFactory
    //{
    //    private readonly IPageCacheService _pageCacheService;

    //    public CachedParticipantTaskPageRoute(IPageCacheService pageCacheService)
    //    {
    //        _pageCacheService = pageCacheService;
    //    }

    //    public override Element GetOrCreate()
    //    {
    //        // Retrieve necessary parameters from a shared service or static property.
    //        // For example, assume you have a shared service that holds the current TaskConfigurationDtoId.
    //        Guid taskConfigId = SharedNavigationParameters.CurrentTaskConfigurationId; // You need to implement this.
    //        double appHeight = Application.Current.MainPage.Height;

    //        // Synchronously retrieve the cached page.
    //        var task = _pageCacheService.GetPageAsync(taskConfigId, appHeight);
    //        task.Wait(); // Ensure the page is preloaded so this wait is minimal.
    //        return task.Result;
    //    }

    //    public override Element GetOrCreate(IServiceProvider services)
    //    {
    //        // Optionally use the provided IServiceProvider, or simply call the parameterless version.
    //        return GetOrCreate();
    //    }
    //}
}