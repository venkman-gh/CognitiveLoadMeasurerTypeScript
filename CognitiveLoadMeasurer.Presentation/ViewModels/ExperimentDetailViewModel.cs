using CognitiveLoadMeasurer.Domain;
using CognitiveLoadMeasurer.Domain.Helpers;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Presentation.Models;
using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.Presentation.Views;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Services;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.ExperimentDetailPage.Facade;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Collections.Specialized;


namespace CognitiveLoadMeasurer.Presentation.ViewModels
{

    public partial class ExperimentDetailViewModel : BaseViewModel, IQueryAttributable
    {
        [ObservableProperty]
        private Guid experimentId;
        [ObservableProperty]
        private ResearcherDto researcherDto;
        [ObservableProperty]
        private ExperimentDto experimentDto;
        [ObservableProperty]
        private string description;
        [ObservableProperty]
        private string debriefingDescription;
        [ObservableProperty]
        private string gridComplexityBaselineSize;
        private int _previousGridComplexityBaselineSize { get; set; }
        private double usableAppHeight;
        [ObservableProperty]
        private bool isEnabled = true;
        [ObservableProperty]
        private bool isEnabledAddTasks = true;
        [ObservableProperty]
        private bool isEnabledResults = true;
        [ObservableProperty]
        private bool isVisible;
        private bool _hasLoaded = false;

        [ObservableProperty]
        private int taskConfigurationsCount;
        [ObservableProperty]
        private int participantsCount;
        [ObservableProperty]
        private TaskConfigurationViewModelItem taskConfigurationViewModelItem;
        [ObservableProperty]
        private Object selectedTaskConfigurationViewModelItem;
        [ObservableProperty]
        private bool isLoading;
        public ObservableCollection<TaskConfigurationViewModelItem> TaskConfigurationViewModelItems { get; set; } = new();


        private readonly IExperimentDetailPageFacade experimentDetailPageFacade;
        private readonly IActionSheetDialogService actionSheetDialogService;
        private readonly IDisplayAlertDialogService displayAlertDialogService;
        private readonly IPageCacheService pageCacheService;
        private readonly Debouncer debouncer;
        private readonly IFullScreenService fullScreenService;
        private readonly IAppLogger appLogger;

        public ExperimentDetailViewModel(
        IExperimentDetailPageFacade experimentDetailPageFacade,
        IActionSheetDialogService actionSheetDialogService,
        IDisplayAlertDialogService displayAlertDialogService,
        IFileDirectoryManager fileDirectoryManager,
        IPageCacheService pageCacheService,
        Debouncer debouncer,
        AppWindowService appWindowService,
        IFullScreenService fullScreenService,
        IAppLogger appLogger
    ) : base(appWindowService)
        {
                 this.experimentDetailPageFacade = experimentDetailPageFacade;
                this.actionSheetDialogService = actionSheetDialogService;
                this.displayAlertDialogService = displayAlertDialogService;
                this.pageCacheService = pageCacheService;
                this.debouncer = debouncer;
                this.fullScreenService = fullScreenService;

                TaskConfigurationViewModelItems.CollectionChanged += (_, _) =>
                {
                    MainThread.InvokeOnMainThreadAsync(UpdateOrderAsync);
                };

                _previousGridComplexityBaselineSize = CoreConstants.GridComplexityBaselineSize;
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {

            if (query.TryGetValue("experimentId", out var id))
            {

                if (Guid.TryParse(id as string, out Guid experimentId))
                {
                    ExperimentId = experimentId;
                }
            }
        }

     //   public void EnterFullScreen() => fullScreenService.EnterFullScreenForCurrentWindow();
        public void ExitFullScreen() => fullScreenService.ExitFullScreenForCurrentWindow();

        public async Task LoadDataAsync(double usableAppheight)
        {
            try
            {
                await GetExperimentAsync();
                await GetResearcherAsync();
                await LoadTaskConfigurationsAsync();
                usableAppHeight = usableAppheight;
                GetNrOfParticipants();
            }
            catch (Exception ex)
            {
                appLogger.LogFatal($"{nameof(LoadDataAsync)} failed on ExperimentDetailViewModel: {ex}\n");
                throw;
            }
        }
    


        private async Task GetExperimentAsync()
        {
            var expDtoResult = await experimentDetailPageFacade.GetExperimentDtoAsync(experimentId);
            if (!expDtoResult.Success)
            {
                await displayAlertDialogService.DisplayAlertAsync("Error", $"{expDtoResult.Message}", "OK");
                return;
            }
            ExperimentDto = expDtoResult.Data;

            Description = ExperimentDto.Description;
            DebriefingDescription = ExperimentDto.DebriefingDescription;
            GridComplexityBaselineSize = ExperimentDto.GridComplexityBaselineSize.ToString();
            experimentDetailPageFacade.SetExperimentTitleForFolder(ExperimentDto.Title);

            IsEnabledAddTasks = !(await AnyParticipantTaskResultsPresent(experimentId)).Success;
            IsEnabledResults = !IsEnabledAddTasks;
        }

        private async Task<OperationResult> AnyParticipantTaskResultsPresent(Guid expId)
        {
            return await experimentDetailPageFacade.AnyParticipantTaskResultsPresentAsync(expId);
        }


        private async Task GetResearcherAsync()
        {
            var rDto = await experimentDetailPageFacade.GetResearcherDtoAsync(ExperimentDto.CreatedBy);
            if (!rDto.Success)
                await displayAlertDialogService.DisplayAlertAsync("Error", $"Researcher {ExperimentDto.CreatedBy} not found.", "OK");
            ResearcherDto = rDto.Data;
        }

        public async Task<OperationResult<List<ExperimentTaskDto>>> GetTasksInExperimentAsync()
        {
            return await experimentDetailPageFacade.GetTasksInExperimentAsync(ExperimentId, true);
        }

     


        public async Task LoadTaskConfigurationsAsync()
        {
            var tasksInExpDto = await GetTasksInExperimentAsync();

            MainThread.BeginInvokeOnMainThread(async () =>
            {
                _hasLoaded = false;

                TaskConfigurationViewModelItems.Clear();

                var sortedTasks = tasksInExpDto.Data
                 .Select(exTask =>
                 {
                     // Sort inner shape images by filename
                     exTask.TaskConfigurationDto.TaskConfigurationShapeImageDtos = exTask
                         .TaskConfigurationDto
                         .TaskConfigurationShapeImageDtos
                         .OrderBy(s => s.ShapeImageDto.FileName, StringComparer.OrdinalIgnoreCase)
                         .ToList();

                     return new TaskConfigurationViewModelItem(
                         exTask.TaskConfigurationDto,
                         TaskConfigurationViewModelItems,
                         HandleDuplicateAsync
                     );
                 })
                 .OrderBy(taskVm => int.TryParse(taskVm.Nr, out int num) ? num : int.MaxValue)
                 .ThenBy(taskVm => int.TryParse(taskVm.TaskConfigurationDto.Nr, out int num2) ? num2 : int.MaxValue)
                 .ToList();



                foreach (var taskViewModel in sortedTasks)
                {
                    TaskConfigurationViewModelItems.Add(taskViewModel);
                }

                TaskConfigurationsCount = TaskConfigurationViewModelItems.Count;
                IsVisible = TaskConfigurationViewModelItems.Count > 0;

                _hasLoaded = true;

                if (TaskConfigurationViewModelItems.Count > 0)
                {
                    TaskConfigurationViewModelItems.CollectionChanged += OnCollectionChanged;
                }
            });
        }


        public async Task HandleDuplicateAsync(TaskConfigurationViewModelItem original)
        {
            var clonedDto = await experimentDetailPageFacade.CloneTaskConfigurationAsync(original.TaskConfigurationDto);
            var saveResult = await experimentDetailPageFacade.SaveTaskConfigurationAsync(ExperimentDto, clonedDto.Data);
            if (!saveResult.Success)
                await displayAlertDialogService.DisplayAlertAsync("Error", $"{saveResult.Message}", "OK");

            var newItem = new TaskConfigurationViewModelItem(
                clonedDto.Data,
                TaskConfigurationViewModelItems,
                HandleDuplicateAsync 
            );

            int index = TaskConfigurationViewModelItems.IndexOf(original);
            TaskConfigurationViewModelItems.Insert(index + 1, newItem);
        }



        partial void OnGridComplexityBaselineSizeChanged(string value)
        {
            _ = debouncer.DebounceAsync(async () =>
            {
                if (!int.TryParse(value, out var parsed) || parsed < 4)
                {
                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        GridComplexityBaselineSize = _previousGridComplexityBaselineSize.ToString();
                        displayAlertDialogService.DisplayAlertAsync("Error", "Please enter a valid number (≥ 4).", "OK");
                    });
                    return;
                }

                _previousGridComplexityBaselineSize = parsed;

                if (ExperimentDto != null)
                {
                    ExperimentDto.GridComplexityBaselineSize = parsed;
                    var result = await experimentDetailPageFacade.UpdateExperimentDtoAsync(ExperimentDto);
                    if (!result.Success)
                    {
                        await displayAlertDialogService.DisplayAlertAsync("Error", result.Message, "OK");
                    }
                }
            }, 3000);
        }




        private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (!_hasLoaded) return;

            MainThread.InvokeOnMainThreadAsync(UpdateOrderAsync);
        }

        public void GetNrOfParticipants()
        {
            ParticipantsCount = ExperimentDto.ParticipantsInExperimentDto.Count;
        }

        partial void OnDescriptionChanged(string oldValue, string newValue)
        {
            if (ExperimentDto != null)
            {
                ExperimentDto.Description = newValue;
            }

            debouncer.DebounceAsync(async () =>
            {
                await experimentDetailPageFacade.UpdateExperimentDtoAsync(ExperimentDto);
            }, 1000);
        }

        partial void OnDebriefingDescriptionChanged(string oldValue, string newValue)
        {
            if (ExperimentDto != null)
            {
                ExperimentDto.DebriefingDescription = newValue;
            }

            debouncer.DebounceAsync(async () =>
            {
                await experimentDetailPageFacade.UpdateExperimentDtoAsync(ExperimentDto);
            }, 1000);
        }


        public async Task PreloadGridOfTaskConfigurationDtos()
        {
            List<Grid> grids = new List<Grid>();
            foreach (var taskConViewModelItem in TaskConfigurationViewModelItems)
            {
                // Preload the grid for each task configuration.
                // var grid = await gridCacheService.GetGridAsync(config, windowSizeService.CurrentHeight);
                //  grids.Add(grid);
                // Optionally, store these grids for quick navigation.
                await pageCacheService.GetParticipantTaskPageAsync(taskConViewModelItem.TaskConfigurationDto.TaskConfigurationDtoId, usableAppHeight);
            }
        }


        [RelayCommand]
        public async Task GoToTaskConfigurationPageAsync()
        {
            var navigationParams = new Dictionary<string, object>
            {
                { "isEnabledSave", true.ToString() },
                { "experimentId", ExperimentDto.ExperimentId.ToString() },
                { "taskConfigNr", TaskConfigurationsCount.ToString() }
            };

            //   var route = $"{nameof(TaskConfigurationPage)}?experimentId={ExperimentDto.ExperimentId}&taskConfigNr={TaskConfigurationsCount}";
            var route = $"{nameof(TaskConfigurationPage)}";
            await Shell.Current.GoToAsync(route, navigationParams);
        }



        public async Task GoToTaskConfigurationPageAsync(Guid taskId)
        {
            var navigationParams = new Dictionary<string, object>
            {
                { "taskId", taskId.ToString() },
                { "experimentId", ExperimentId.ToString() },
                { "isEnabledSave", true.ToString() }, //makes sure a taskConfig cannot be changed and saved by the user when navigated from this page
            };

            var route = $"{nameof(TaskConfigurationPage)}";
            await Shell.Current.GoToAsync(route, navigationParams);
        }



        public async Task GoToCachedTaskConfigurationPreviewPageAsync(Guid taskId)
        {
            if (usableAppHeight <1)
            {
                await displayAlertDialogService.DisplayAlertAsync("Error", "App height is not set", "Ok");
                return;
            }
            TaskConfigurationPreviewPage cachedPage = await pageCacheService.GetTaskConfigurationPreviewPageAsync(taskId, usableAppHeight);
            // Push the cached page onto the navigation stack.
            await Shell.Current.Navigation.PushAsync(cachedPage);
        }


        [RelayCommand]
        public async Task GoToAllParticipantsAsync()
        {
            await PreloadGridOfTaskConfigurationDtos();

            var route = $"{nameof(AllParticipantsPage)}?experimentId={ExperimentId}&shuffleTasks={ExperimentDto.RandomizeTasks}";
            await Shell.Current.GoToAsync(route);
        }


        [RelayCommand]
        public async Task GoToExperimentResultsAsync()
        {
            var route = $"{nameof(ExperimentResultsPage)}?experimentId={ExperimentId}";
            await Shell.Current.GoToAsync(route);
        }


        public void OnSwitchToggled(bool isToggled)
        {
            ExperimentDto.RandomizeTasks = isToggled;
            _ = UpdateExperimentAsync();
        }




        private async Task UpdateExperimentAsync()
        {
            await experimentDetailPageFacade.UpdateExperimentAsync(ExperimentDto);
        }






        [RelayCommand]
        public async Task HandleItemSelectionAsync()
        {
            if (SelectedTaskConfigurationViewModelItem == null)
                return;

            try
            {
                TaskConfigurationViewModelItem = SelectedTaskConfigurationViewModelItem as TaskConfigurationViewModelItem;
                string[] buttons = { "Edit task", "Delete", "Preview" };
                string title = "Choose an action";
                string cancel = "Cancel";
                string destroy = null;

                string userChoice = await actionSheetDialogService.DisplayActionSheetAsync(title, cancel, destroy, buttons);

                switch (userChoice)
                {
                    case "Edit task":
                        await GoToTaskConfigurationPageAsync(TaskConfigurationViewModelItem.TaskConfigurationDto.TaskConfigurationDtoId);
                        break;
                    case "Delete":
                        bool areYouSure = await displayAlertDialogService.DisplayAlertAsync("Warning", "Are you sure? The task will be deleted from this experiment.", "Yes", "Cancel");
                        if (areYouSure)
                        {
                            await experimentDetailPageFacade.DeleteTaskConfigurationAsync((Guid)TaskConfigurationViewModelItem.TaskConfigurationDto.TaskConfigurationDtoId);
                            ExperimentDto.ExperimentTasksDto.RemoveAll(t => t.TaskConfigurationId == TaskConfigurationViewModelItem.TaskConfigurationDto.TaskConfigurationDtoId);
                            await LoadTaskConfigurationsAsync();
                        }
                        break;

                    case "Preview":
                        await GoToCachedTaskConfigurationPreviewPageAsync(TaskConfigurationViewModelItem.TaskConfigurationDto.TaskConfigurationDtoId);
                        break;

                    default:
                        break;
                }
            }
            finally
            {
                // Reset the selection to prevent re-triggering
                SelectedTaskConfigurationViewModelItem = null;
            }
        }



        public async Task UpdateOrderAsync()
        {
            for (int i = 0; i < TaskConfigurationViewModelItems.Count; i++)
            {
                string nr = (i + 1).ToString();
                var taskConfigDto = TaskConfigurationViewModelItems[i].TaskConfigurationDto;
                if (taskConfigDto != null)
                {
                    taskConfigDto.Nr = nr;
                    var result = await experimentDetailPageFacade.UpdateTaskConfigurationAsync(taskConfigDto);
                }
                TaskConfigurationViewModelItems[i].Nr = nr;
                TaskConfigurationViewModelItems[i].IsMoveUpEnabled = i > 0;
                TaskConfigurationViewModelItems[i].IsMoveDownEnabled = i < TaskConfigurationViewModelItems.Count - 1;
            }
        }




    }
}



