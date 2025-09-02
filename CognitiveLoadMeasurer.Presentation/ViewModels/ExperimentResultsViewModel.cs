using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsPage.Facade;
using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{
    public partial class ExperimentResultsViewModel : BaseViewModel, IQueryAttributable
    {
        public Guid ExperimentId { get; set; }
        [ObservableProperty]
        private ResearcherDto researcherDto;
        [ObservableProperty]
        private ExperimentDto experimentDto;
        [ObservableProperty]
        private bool isVisible;




        private readonly IDisplayAlertDialogService displayAlertDialogService;
        private readonly IExperimentResultsPageFacade experimentResultsPageFacade;

        public ExperimentResultsViewModel(
          
            IDisplayAlertDialogService displayAlertDialogService,
            IExperimentResultsPageFacade experimentResultsPageFacade,
            AppWindowService appWindowService
            ) : base(appWindowService)
        {

            this.displayAlertDialogService=displayAlertDialogService;
            this.experimentResultsPageFacade=experimentResultsPageFacade;
        }
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("experimentId", out var id))
            {

                if (Guid.TryParse(id as string, out Guid expId))
                {
                    this.ExperimentId = expId;
                }
            }
        }

     
    }
}
