using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.Presentation.Views;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.ParticipantWelcomePage.Facade;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{
    public partial class ParticipantWelcomeViewModel: ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private string pageTitle = "Welcome!";
        [ObservableProperty]
        private string message;
        private bool messageFirstRun = true;
        private Guid experimentId;
        private Guid participantId;
        private double windowWidth; // Calculated here and passed to ParticipantTaskPage to be saved in ParticipantTaskDto
        private double usableAppHeight;
        private double windowHeight;
        [ObservableProperty]
        private ExperimentDto experimentDto;
        [ObservableProperty]
        private ParticipantDto participantDto;
        private List<TaskConfigurationDto> tasksInExperiment = new List<TaskConfigurationDto>();
        [ObservableProperty]
        private bool isVisibleCircle;
        [ObservableProperty] 
        private bool isVisible;
        private bool isShuffled;
        private bool shouldShuffle;
        private int nrOfTasks;

        [ObservableProperty]
        private bool allTasksCompleted = false;
        [ObservableProperty]
        private bool taskCompleted = false; // used as query parameter
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotLoading))]
        private bool isLoading;
        public bool IsNotLoading => !IsLoading;
        [ObservableProperty]
        private int currentTaskIndex;
        private List<Guid> completedTaskIds = new List<Guid>();  // Initialize the list of completed tasks
        private TaskConfigurationDto[] shuffledTasksArray;
        private readonly IParticipantWelcomePageFacade participantWelcomePageFacade;
        private readonly IPageCacheService pageCacheService;
        private readonly IDisplayAlertDialogService displayAlertDialogService;
        private readonly IFullScreenService fullScreenService;

        public EmotivControlPanelViewModel EmotivControlPanelVM { get; }
        public EyeTrackerControlPanelViewModel EyeTrackerControlPanelVM { get; }

        public ParticipantWelcomeViewModel(
            IParticipantWelcomePageFacade participantWelcomePageFacade,
            IPageCacheService pageCacheService,
            EmotivControlPanelViewModel emotivControlPanelViewModel,
            EyeTrackerControlPanelViewModel eyeTrackerControlPanelViewModel,
            IDisplayAlertDialogService displayAlertDialogService,
            IFullScreenService fullScreenService
            )
        {
         
            this.participantWelcomePageFacade=participantWelcomePageFacade;
            this.pageCacheService=pageCacheService;
            this.EmotivControlPanelVM =emotivControlPanelViewModel;
            EyeTrackerControlPanelVM=eyeTrackerControlPanelViewModel;
            this.displayAlertDialogService=displayAlertDialogService;
            this.fullScreenService=fullScreenService;
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("experimentId", out var id) && id is Guid experimentGuid)
            {
                experimentId = experimentGuid;
            }

            if (query.TryGetValue("participantId", out var pId) && pId is Guid participantGuid)
            {
                participantId = participantGuid;
            }


            if (query.TryGetValue("windowWidth", out var width) && width is double parsedWidth)
            {
                windowWidth = parsedWidth;
            }

            if (query.TryGetValue("windowHeight", out var height) && height is double parsedHeight)
            {
                windowHeight = parsedHeight;
            }
        
            // Check if task completion status is passed
            if (query.TryGetValue("IsTaskCompleted", out var isCompleted) && isCompleted is string isCompletedString)
            {
                if (bool.TryParse(isCompletedString, out bool taskCompleted))
                {
                    TaskCompleted = taskCompleted;

                    // Only process TaskId if the task is actually completed
                    if (TaskCompleted && query.TryGetValue("TaskId", out var taskId) && taskId is string taskIdString)
                    {
                        if (Guid.TryParse(taskIdString, out var parsedTaskId))
                        {
                            completedTaskIds.Add(parsedTaskId); 
                        }
                    }
                }
            }
        }

        public void EnterFullScreen() => fullScreenService.EnterFullScreenForCurrentWindow();
        public void ExitFullScreen() => fullScreenService.ExitFullScreenForCurrentWindow();

        public async Task LoadDataAsync(double usableAppheight)
        {
            usableAppHeight = usableAppheight;    
            IsLoading = true;
            IsVisibleCircle = false;
            IsVisible = false;
            await GetExperimentAsync();
            if (messageFirstRun)
            {
                Message = $"{ExperimentDto.Description}\n\nClick on the red circle to load the next task. Keep the mouse centered on the circle.";
                messageFirstRun = false;
            }
            await GetParticipantAsync();
            await GetTaskConfigurationDtosAsync();
            await EyeTrackerControlPanelVM.UpdateStatusAsync();
            await EmotivControlPanelVM.InitializeHeadsetAsync();
            await StartEmotivSessionAsync();
            IsVisibleCircle = CanStartNextTask();
            IsVisible = true;
            IsLoading = false;
        }


        public async Task GetExperimentAsync()
        {
            if (experimentId != Guid.Empty)
            {
                var expDtoResult = await participantWelcomePageFacade.GetExperimentDtoAsync(experimentId);
                if (!expDtoResult.Success)
                {
                    await displayAlertDialogService.DisplayAlertAsync("Error", $"{expDtoResult.Message}", "OK");
                    return;
                }
                ExperimentDto = expDtoResult.Data;

                shouldShuffle = ExperimentDto.RandomizeTasks;
            }
        }

        public async Task<OperationResult<List<ExperimentTaskDto>>> GetTasksInExperimentAsync()
        {
            return await participantWelcomePageFacade.GetTasksInExperimentAsync(experimentId, true);
        }

        public async Task GetTaskConfigurationDtosAsync()
        {
            var tasksInExpDto = await GetTasksInExperimentAsync();
            nrOfTasks = tasksInExpDto.Data.Count;
            foreach (var et in tasksInExpDto.Data)
            {
                if (!completedTaskIds.Contains(et.TaskConfigurationId))
                {
                    tasksInExperiment.Add(et.TaskConfigurationDto);
                }
            }

            tasksInExperiment = tasksInExperiment
                .OrderBy(task => int.TryParse(task.Nr, out int num) ? num : int.MaxValue) //  Sorts numerically, places invalid values last
                .ToList();

            if (tasksInExperiment.Count > 0 && !isShuffled)
            {
                ShuffleTasks(tasksInExperiment, shouldShuffle);
            }

            StartNextTaskCommand.NotifyCanExecuteChanged();
        }


        public async Task GetParticipantAsync()
        {
            var pDto = await participantWelcomePageFacade.GetParticipantDtoasync(participantId);
            if (pDto == null)
            {
                throw new KeyNotFoundException($"Participant not found with id {participantId}");
            }
            ParticipantDto = pDto.Data;
            PageTitle = $"Welcome {ParticipantDto.Name}!";
        }

        private void ShuffleTasks(List<TaskConfigurationDto> tasks, bool shouldShuffle)
        {
            if (shouldShuffle)
            {

                Random rng = new Random();
                int n = tasks.Count;

                // Convert ObservableCollection to an array for shuffling
                TaskConfigurationDto[] taskArray = tasks.ToArray();

                while (n > 1)
                {
                    int k = rng.Next(n--);
                    var value = taskArray[k];
                    taskArray[k] = taskArray[n];
                    taskArray[n] = value;
                }

                tasks.Clear();
                foreach (var task in taskArray)
                {
                    tasks.Add(task);
                }
                shuffledTasksArray = taskArray; 
            } else
            {
                shuffledTasksArray = tasks.ToArray();
            }
            isShuffled = true; 
        }

    

        [RelayCommand(CanExecute = nameof(CanStartNextTask))]
        public async Task StartNextTaskAsync()
        {
            if (shuffledTasksArray.Length > 0)
            {
                var nextTask = shuffledTasksArray[CurrentTaskIndex]; 
                CurrentTaskIndex++;
                await GoToCachedParticipantTaskPageAsync(nextTask.TaskConfigurationDtoId);
                await Task.Delay(1000);
                if (shuffledTasksArray.Length == CurrentTaskIndex)
                {
                    AllTasksCompleted = true;
                    IsVisibleCircle = false;
                    Message = $"{ExperimentDto.DebriefingDescription}";
                } else
                {
                    Message = $"You completed task {CurrentTaskIndex} of {nrOfTasks}\nPress the red circle and keep the mouse centered on the circle.";
                }
            }
        }

          private bool CanStartNextTask() => shuffledTasksArray != null && CurrentTaskIndex < shuffledTasksArray.Length;

        private async Task<bool> StartEmotivSessionAsync()
        {
            // Since the creation of a session can take up a few seconds, we do this on this page and not during the recording of Emotiv data.
            if(EmotivControlPanelVM.UseHeadset && EmotivControlPanelVM.IsConnected)
            {
                return await participantWelcomePageFacade.StartEmotivSessionAsync(EmotivControlPanelVM.StreamOptions);
            }
            return false;
        }



        public async Task GoToCachedParticipantTaskPageAsync( Guid taskId)
        {
            ParticipantTaskPage cachedPage = await pageCacheService.GetParticipantTaskPageAsync(taskId, usableAppHeight);
            cachedPage.ViewModel.ExperimentId = experimentId;
            cachedPage.ViewModel.ParticipantId = participantId;
            cachedPage.ViewModel.WindowWidth = windowWidth;
            cachedPage.ViewModel.WindowHeight = windowHeight;
            // Push the cached page onto the navigation stack.
            await Shell.Current.Navigation.PushAsync(cachedPage);
        }

        [RelayCommand]
        public async Task ReturnToExperimentAsync()
        {
            await Shell.Current.GoToAsync("../..");
        }

    }
}
