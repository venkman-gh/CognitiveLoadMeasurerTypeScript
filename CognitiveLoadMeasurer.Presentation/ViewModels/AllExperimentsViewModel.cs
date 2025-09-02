using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Services;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Presentation.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveloadMeasurer.UseCases.UseCases.AllExperimentsPage.Facade;
using System.Threading.Tasks;
using CognitiveloadMeasurer.UseCases.UseCases.AllExperimentsPage;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{


    public partial class AllExperimentsViewModel: BaseViewModel, IQueryAttributable
    {
        [ObservableProperty]
        private string message;
        [ObservableProperty]
        private string pageTitle;
        [ObservableProperty]
        private ResearcherDto researcherDto;       
        [ObservableProperty]
        private Guid researcherId;
        [ObservableProperty]
        private ExperimentDto experimentDto;
        [ObservableProperty]
        private bool isVisible;
        [ObservableProperty]
        private bool isVisible2;
        [ObservableProperty]
        private bool isEnabled = true;


        public ObservableCollection<ExperimentDto> ExperimentDtos { get; set; } = new ObservableCollection<ExperimentDto>();
       
        private readonly IActionSheetDialogService actionSheetDialogService;
        private readonly IDisplayAlertDialogService displayAlertDialogService;
        private readonly ILocalAppSettings appFolderService;
        private readonly IAllExperimentsPageFacade allExperimentsPageFacade;

        public AllExperimentsViewModel
            (
              
                IActionSheetDialogService actionSheetDialogService,
                IDisplayAlertDialogService displayAlertDialogService,
                ILocalAppSettings appFolderService,
                AppWindowService appWindowService,
                IAllExperimentsPageFacade allExperimentsPageFacade
            ) : base(appWindowService)
        {
         
            this.actionSheetDialogService=actionSheetDialogService;
            this.displayAlertDialogService=displayAlertDialogService;
            this.appFolderService=appFolderService;
            this.allExperimentsPageFacade=allExperimentsPageFacade;
            PageTitle = "All Experiments Page";
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("researcherId", out var researcherId))
            {
                if (Guid.TryParse(researcherId as string, out Guid parsedResearcherId))
                {
                    ResearcherId = parsedResearcherId;
              //      Debug.WriteLine($"experimentId set via ApplyQueryAttributes: {ResearcherId}");
                }
            }
        }


        public async Task LoadDataAsync()
        {
            CreateNewExperiment();
            await GetResearcherAsync();
            await GetAllExperimentsAsync();
        }

        public async Task GetAllExperimentsAsync()
        {
            var experiments = (await allExperimentsPageFacade.GetExperimentsForResearcherAsync(ResearcherId)).Data;
            var sortedExperiments = experiments.OrderBy(e => e.Title).ToList();

            MainThread.BeginInvokeOnMainThread(() =>
            {
                ExperimentDtos.Clear();
                foreach (var expDto in sortedExperiments)
                {
                    ExperimentDtos.Add(expDto);
                }

                IsVisible2 = sortedExperiments.Any();
            });
        }


        public async Task CreateNewExperiment()
        {
            if (ResearcherId == Guid.Empty)
            {
                await displayAlertDialogService.DisplayAlertAsync("Error", "No researcher id provided. ", "OK");
                return;
            }
            ExperimentDto = allExperimentsPageFacade.CreateEmptyExperiment(ResearcherId);
        }


        public async Task GetResearcherAsync()
        {
            if (ResearcherId != Guid.Empty)
            {
                // Retrieve the existing researcher instance from the database
                var rDto = await allExperimentsPageFacade.GetResearcherAsync(ResearcherId);
                if (!rDto.Success)
                {
                    await displayAlertDialogService.DisplayAlertAsync("Error", $"{rDto.Message}", "OK");
                }
                else
                {
                    ResearcherDto = rDto.Data;
                    PageTitle = $"All experiments created by {ResearcherDto.FullName}";
                }
            }
        }

        [RelayCommand]
        public async Task GoToExperimentDetailAsync(ExperimentDto e)
        {
            if (e != null)
            {
                var route = $"{nameof(ExperimentDetailPage)}?experimentId={e.ExperimentId}";
                await Shell.Current.GoToAsync(route);
            }
        }



        [RelayCommand]
        public async Task SaveNewExperimentAsync()
        {
            IsEnabled = false;
            await Task.Delay(200);
            IsVisible = false;
            Message = string.Empty;

            if (ResearcherDto == null)
            {
                Message = "Researcher not found";
                IsVisible = true;
                IsEnabled = true;
                return;
            }
            ExperimentDto.CreatedBy = ResearcherDto.ResearcherDtoId;

            var result = await allExperimentsPageFacade.SaveExperimentAsync(ExperimentDto);

            if (!result.Success)
            {
                Message = result.Message;
                IsVisible = true;
            }
            else
            {
                await LoadDataAsync();
            }

            IsEnabled = true;
        }




        public async Task DeleteExperimentAsync(ExperimentDto e)
        {
            if (e != null)
            {

                var result = await allExperimentsPageFacade.DeleteExperimentAsync(e);
                if (!result.Success)
                {
                    await displayAlertDialogService.DisplayAlertAsync("Error", $"{result.Message}");
                    ExperimentDtos.Remove(e);
                    return;
                }
                await GetAllExperimentsAsync();
            }
        }


        public async Task HandleItemSelectionAsync(ExperimentDto exp)
        {
            var experiment = exp;
            string[] buttons = { "Edit experiment",  "Delete"};
            string title = "Choose an action";
            string cancel = "Cancel";
            string destroy = null; // No destructive action in this case

            string userChoice = await actionSheetDialogService.DisplayActionSheetAsync(title, cancel, destroy, buttons);

            switch (userChoice)
            {
                case "Delete":
                    bool areYouSure = await displayAlertDialogService.DisplayAlertAsync("Warning", "Are you sure? The experiment and related participants will be deleted. The tasks on this experiment will not be deleted", "Yes", "Cancel");
                    if (areYouSure)
                    {
                        await DeleteExperimentAsync(exp);
                        await LoadDataAsync();
                    }
                    break;

                case "Edit experiment":
                    await GoToExperimentDetailAsync(exp);
                    break;
                default:
                    // Handle cancel action
                    break;
            }
        }
    }
}

