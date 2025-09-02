using CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage.Facade;
using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.Presentation.Views;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{

    public partial class AllParticipantsViewModel: BaseViewModel, IQueryAttributable
    {
        public ObservableCollection<ParticipantDto> Participants { get; set; } = new ObservableCollection<ParticipantDto>();
        [ObservableProperty]
        private ParticipantDto participantDto;
        [ObservableProperty]
        private Guid experimentId;
        [ObservableProperty]
        private ExperimentDto experimentDto;
        [ObservableProperty]
        public string message;
        [ObservableProperty]
        private bool isEnabled = true;
        [ObservableProperty]
        private bool isVisible;
        [ObservableProperty]
        private bool shuffleTasks;
        [ObservableProperty]
        private bool createVisualizations;
        private readonly IExperimentRepository experimentService;
        private readonly IParticipantRepository participantService;
        private readonly IParticipantDtoFactory participantDtoFactory;
        private readonly IParticipantExperimentFactory participantExperimentFactory;
        private readonly IParticipantExperimentRepository participantExperimentService;
        private readonly IParticipantExperimentDtoFactory participantExperimentDtoFactory;
        private readonly IExperimentDtoFactory experimentDtoFactory;
        private readonly IActionSheetDialogService actionSheetDialogService;
        private readonly IDisplayAlertDialogService displayAlertDialogService;
        private readonly IParticipantTaskRepository participantTaskService;
        private readonly IDataTransferService dataTransferService;
        private readonly IFileDirectoryManager fileDirectoryManager;
        private readonly ITaskConfigurationRepository taskConfigurationService;
        private readonly IPageCacheService pageCacheService;
        private readonly ILocalAppSettings appFolderService;
        private readonly IAllParticipantsPageFacade allParticipantsPageFacade;

        public AllParticipantsViewModel(
            IExperimentRepository experimentService, 
            IParticipantRepository participantService, 
            IParticipantDtoFactory participantDtoFactory,
            IExperimentDtoFactory experimentDtoFactory,
            IParticipantExperimentFactory participantExperimentFactory, 
            IParticipantExperimentRepository participantExperimentService,
            IParticipantExperimentDtoFactory participantExperimentDtoFactory,
            IActionSheetDialogService actionSheetDialogService, 
            IDisplayAlertDialogService displayAlertDialogService,
            IParticipantTaskRepository participantTaskService,
            IDataTransferService dataTransferService,
            IFileDirectoryManager fileDirectoryManager,
            ITaskConfigurationRepository taskConfigurationService,
            IPageCacheService pageCacheService,
            ILocalAppSettings appFolderService,
            IAllParticipantsPageFacade allParticipantsPageFacade,
            AppWindowService appWindowService 
            ) : base(appWindowService)
        {
            this.experimentService=experimentService;
            this.participantService=participantService;
            this.participantDtoFactory=participantDtoFactory;
            this.participantExperimentFactory=participantExperimentFactory;
            this.participantExperimentService=participantExperimentService;
            this.participantExperimentDtoFactory=participantExperimentDtoFactory;
            this.experimentDtoFactory=experimentDtoFactory;
            this.actionSheetDialogService=actionSheetDialogService;
            this.displayAlertDialogService=displayAlertDialogService;
            this.participantTaskService=participantTaskService;
            this.dataTransferService=dataTransferService;
            this.fileDirectoryManager=fileDirectoryManager;
            this.taskConfigurationService=taskConfigurationService;
            this.pageCacheService=pageCacheService;
            this.appFolderService=appFolderService;
            this.allParticipantsPageFacade=allParticipantsPageFacade;
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            // Catch experimentId
            if (query.TryGetValue("experimentId", out var experimentId))
            {
                if (Guid.TryParse(experimentId as string, out Guid parsedExperimentId))
                {
                    ExperimentId = parsedExperimentId;
                    // Debug.WriteLine($"experimentId set via ApplyQueryAttributes: {ExperimentId}");
                }
            }

            // Catch shuffleTasks
            if (query.TryGetValue("shuffleTasks", out var shuffleTasks))
            {
                if (shuffleTasks is string shuffleTasksString && bool.TryParse(shuffleTasksString, out bool parsedShuffleTasks))
                {
                    ShuffleTasks = parsedShuffleTasks;
                }
            }
        }

        public async Task LoadDataAsync()
        {
            await GetExperimentAsync();
            CreateParticipant();
            await GetAllParticipantsAsync();
        }


        public async Task GetExperimentAsync()
        {
            if (ExperimentId != Guid.Empty)
            {
                var expDtoResult = await allParticipantsPageFacade.GetExperimentAsync(ExperimentId);
                if (!expDtoResult.Success)
                {
                    await displayAlertDialogService.DisplayAlertAsync("Error", $"{expDtoResult.Message}", "OK");
                    return;
                }
                ExperimentDto = expDtoResult.Data;

            }
        }

        public void CreateParticipant()
        {
            ParticipantDto = allParticipantsPageFacade.CreateNewParticipant();
        }


        public async Task GetAllParticipantsAsync()
        {
            var filteredParticipants = await allParticipantsPageFacade.GetExperimentParticipants(ExperimentDto);
            if (!filteredParticipants.Success)
                return;
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Participants.Clear();
                foreach (var p in filteredParticipants.Data)
                {
                    Participants.Add(p);
                }

                IsVisible = Participants.Any();
            });
        }



        public bool CheckIfIdExists(string name)
        {
            return ExperimentDto.ParticipantsInExperimentDto != null &&
                   ExperimentDto.ParticipantsInExperimentDto.Any(p => p.ParticipantDto != null && p.ParticipantDto.Name == name);
        }



        [RelayCommand]
        public async Task SaveNewParticipantAsync()
        {
            IsEnabled = false;

            var result = await allParticipantsPageFacade.SaveNewParticipantAsync(ParticipantDto.Name, ExperimentDto);

            if (result.Success)
            {
                CreateParticipant(); // clears input
                await LoadDataAsync();
            }
            else
            {
                await displayAlertDialogService.DisplayAlertAsync("Error", result.Message, "OK");
            }

            IsEnabled = true;
        }


        [RelayCommand]
        public async Task GoToParticipantWelcomePage(ParticipantDto p)
        {
            var navigationParams = new Dictionary<string, object>
            {
                { "participantId", p.ParticipantDtoId },
                { "experimentId", ExperimentDto.ExperimentId },
                { "shuffleTasks", ShuffleTasks },
                {"windowWidth", WindowWidth }, // Calculated here and passed to ParticipantTaskPage to be saved in ParticipantTaskDto
                {"windowHeight", WindowHeight }
            };
            if (p != null)
            {
                //var route = $"{nameof(ParticipantWelcomePage)}?participantId={p.ParticipantDtoId}&experimentId={ExperimentDto.ExperimentId}&shuffleTasks={ShuffleTasks}";
                var route = $"{nameof(ParticipantWelcomePage)}";
                await Shell.Current.GoToAsync(route, navigationParams);
            }
        }

        public async Task GoToEyeTrackerCalibrationPage()
        {
                var route = $"{nameof(EyeTrackerCalibrationPage)}?experimentId={ExperimentDto.ExperimentId}";
                await Shell.Current.GoToAsync(route);
        }




        public async Task HandleItemSelectionAsync(ParticipantDto p)
        {
            allParticipantsPageFacade.SetParticipantFolderName(p.Name);

            string[] buttons = { "Start experiment", "Calibrate EyeTracker", "Edit", "Remove task results", "Delete" };
            string title = "Choose an action";
            string cancel = "Cancel";
            string destroy = null; // No destructive action in this case
            string userChoice = await actionSheetDialogService.DisplayActionSheetAsync(title, cancel, destroy, buttons);

            switch (userChoice)
            {
                case "Delete":
                    bool areYouSure = await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        return await displayAlertDialogService.DisplayAlertAsync("Warning", "Are you sure? The participant will be deleted.", "Yes", "Cancel");
                    });
                    if (areYouSure)
                    {
                        await allParticipantsPageFacade.DeleteParticipantAsync(ExperimentDto, p.ParticipantDtoId);
                        await GetAllParticipantsAsync();
                    }
                    break;
                case "Start experiment":
                    if (ExperimentDto.ExperimentTasksDto.Count ==0)
                    {
                        await displayAlertDialogService.DisplayAlertAsync("Enter tasks!", "An experiment needs to contain at least one task. Please enter a task.", "OK");
                    } else
                    {
                        bool hasExistingResults = await allParticipantsPageFacade.HasParticipantTaskResultsAsync(ExperimentDto, p.ParticipantDtoId);

                        if (hasExistingResults)
                        {
                            bool userConfirmed = await displayAlertDialogService.DisplayAlertAsync(
                                "Existing Data Detected",
                                "Previous task results exist for this participant. Starting a new experiment will remove the previous data. Do you want to continue?",
                                "Yes", "Cancel");

                            if (!userConfirmed)
                            {
                                // User canceled, do nothing
                                return;
                            }
                        }
                        var removeResult = await allParticipantsPageFacade.RemoveParticipantTaskResultsAsync(ExperimentDto, p.ParticipantDtoId);
                        if (!removeResult.Success)
                        {
                            await displayAlertDialogService.DisplayAlertAsync("Error", removeResult.Message, "OK");
                            return;
                        }
                        await GoToParticipantWelcomePage(p);
                    }
                    break;
                case "Calibrate EyeTracker":
                    await GoToEyeTrackerCalibrationPage();
                    break;
                case "Edit":
                     ParticipantDto = p;
                    break;
                case "Remove task results":
                    bool removeResults = await displayAlertDialogService.DisplayAlertAsync("Warning", "Are you sure? The experiment and related participants will be deleted. The tasks on this experiment will not be deleted", "Yes", "Cancel");
                    if (removeResults)
                    {
                        ParticipantDto = p;
                        var result = await allParticipantsPageFacade.RemoveParticipantTaskResultsAsync(ExperimentDto, p.ParticipantDtoId);

                        if (result.Success)
                        {
                            foreach (var taskConfigId in result.Data)
                            {
                                pageCacheService.InvalidatePage(taskConfigId);
                            }
                        }
                        else
                        {
                            await displayAlertDialogService.DisplayAlertAsync("Error", result.Message, "OK");
                        }
                    }


                    break;
                default:
                    // Handle cancel action
                    break;
            }
        }


    }
}
