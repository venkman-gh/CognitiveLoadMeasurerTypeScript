using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.Views;
using CommunityToolkit.Mvvm.Input;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{
     
    public partial class StartViewModel: BaseViewModel
    {
        private readonly AppWindowService appWindowService;

        public StartViewModel(AppWindowService appWindowService): base(appWindowService)
        {
            this.appWindowService=appWindowService;
        }

        public async Task GoToAllShapeImagesPageAsync()
        {
            var queryParams = new Dictionary<string, object>
            {
                { "isEnabledAddShapesToTask", false.ToString() }
            };

            await Shell.Current.GoToAsync(nameof(AllShapeImagesPage), queryParams);
        }

        public async Task GoToAllResearchersPageAsync()
        {
            await Shell.Current.GoToAsync(nameof(AllResearchersPage));
        }
    }
}
