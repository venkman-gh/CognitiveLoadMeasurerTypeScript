using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.PartipantTaskPage.Facade;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{
    public partial class ParticipantTaskViewModel : ObservableObject //, IQueryAttributable
    {
        [ObservableProperty] Guid participantTaskId;
        [ObservableProperty]
        private Grid cachedGrid;
        [ObservableProperty]
        private string message;
        [ObservableProperty]
       private bool isVisibleLabel;
        [ObservableProperty]
        private ExperimentDto experimentDto;
        [ObservableProperty]
        private bool isIntroVisible = true; // Show intro message & button first
        [ObservableProperty]
        private bool isLoading = true; // Controls the loading overlay
        [ObservableProperty]
        private double gridTranslationX = 5000; // Start the grid off-screen so i t can load in the background
       // [ObservableProperty]
       // private bool isGridVisible; // Controls the grid visibility
      //  [ObservableProperty]
    //    private double gridOpacity = 0; // Start fully hidden
        [ObservableProperty]
        private bool isEnabled = true; 
        [ObservableProperty]
        private bool isItemTapped;
        private int nrOfClicks;
        [ObservableProperty]
        private ObservableCollection<ShapeImageDto> gridImages = new ObservableCollection<ShapeImageDto>();
        //[ObservableProperty]
        //private ShapeImageDto selectedSolutionShapeImageDto;
        public ParticipantDto ParticipantDto { get; set; }
        [ObservableProperty]
        private TaskConfigurationDto taskConfigurationDto;
        public Guid TaskConfigurationId { get; set; } //These guids are public because we preload this page via PageCacheService
        public Guid? ParticipantId { get; set; }
        public Guid ExperimentId { get; set; }
        public double WindowWidth { get; set; }
        public double WindowHeight { get; set; }
        private string pathToEmotivCortexOutputFolder = string.Empty;
 

        private Stopwatch stopwatch;
        public ICommand OnTaskConfigurationShapeItemTappedCommand { get; }

        private readonly IParticipantTaskPageFacade participantTaskPageFacade;
        private readonly IGridFactory gridFactory;
        private readonly IGridInteractionService gridInteractionService;
        private readonly EmotivControlPanelViewModel emotivControlPanelViewModel;
        public readonly EyeTrackerControlPanelViewModel eyeTrackerControlPanelViewModel;
        private readonly IDisplayAlertDialogService displayAlertDialogService;

        public ParticipantTaskViewModel
            (
            IParticipantTaskPageFacade participantTaskPageFacade,
            IGridFactory gridFactory,
            IGridInteractionService gridInteractionService,
            EmotivControlPanelViewModel emotivControlPanelViewModel,
            EyeTrackerControlPanelViewModel eyeTrackerControlPanelViewModel,
            IDisplayAlertDialogService displayAlertDialogService
            )
        {

            this.participantTaskPageFacade=participantTaskPageFacade;
            this.gridFactory=gridFactory;
            this.gridInteractionService=gridInteractionService;
            this.emotivControlPanelViewModel=emotivControlPanelViewModel;
            this.eyeTrackerControlPanelViewModel=eyeTrackerControlPanelViewModel;
            this.displayAlertDialogService=displayAlertDialogService;
        }


        public void Initialize()
        {
            stopwatch = new Stopwatch(); // for every participant a new stopwatch is instantiated
            IsLoading = false;
            IsIntroVisible = true;
        }


        public async Task LoadMethodsAsync()
        {
            if ( ExperimentId != Guid.Empty) // when we preload this page via PageCacheService, we didn't provide the participantId because there can be many participants but the page is the same for all
            {
                var expDtoResult = await participantTaskPageFacade.GetExperimentAsync(ExperimentId); // null exception is thrown in LoadParticipantTaskDataUseCase
                if (!expDtoResult.Success)
                {
                    await displayAlertDialogService.DisplayAlertAsync("Error", $"{expDtoResult.Message}", "OK");
                }
                ExperimentDto = expDtoResult.Data;

            }
            if (TaskConfigurationId != Guid.Empty)
            {
                var tDto = await participantTaskPageFacade.GetTaskConfigurationDtoAsync(TaskConfigurationId);
                if (!tDto.Success)
                    await displayAlertDialogService.DisplayAlertAsync("Error", $"Failed to retrieve task with id {TaskConfigurationId}", "OK");
                TaskConfigurationDto = tDto.Data;
            }
            // We also need the participantId to save the task results, however, this is not set in this method but added later via ApplyQueryAttributes
          
            IsItemTapped = false; // Everytime the page is loaded this should be set to false. Only when a participant conducts an exp this is set to true
            // Now call the use case for generating the task grid items...
          //  await LoadNewTaskAsync(TaskConfigurationDto);
        }

        public async Task PreloadGridAsync(double appHeight)
        {
            IsLoading = true;

            if (TaskConfigurationDto == null)
            {
                await LoadMethodsAsync();
            }
            CachedGrid = gridFactory.CreateGrid(TaskConfigurationDto, appHeight, showSolution: false, drawBorder: false, onCellTapped: async (tappedShape) =>
            {
                await UserPressedShapeImageAsync(tappedShape);
            });
            IsLoading = false;
        }





        public async Task StartActivityAsync()
        {
            ParticipantTaskId = Guid.NewGuid(); // used for filename
            string folderName = TaskConfigurationDto.Nr.ToString();
            bool isStartedGazeData = await participantTaskPageFacade.StartCollectingGazeDataAsync();
            if (emotivControlPanelViewModel.UseHeadset && emotivControlPanelViewModel.IsConnected)
            {
                pathToEmotivCortexOutputFolder = participantTaskPageFacade.GetPathToEmotivCortexOutputFolder(folderName);
                bool startRecording = await participantTaskPageFacade.StartCollectingEmotivCortexDataAsync(pathToEmotivCortexOutputFolder, ParticipantTaskId.ToString(), emotivControlPanelViewModel.StreamOptions, emotivControlPanelViewModel.TimestampFormat);
            }

            var sleep = 3;
            for (int i = 0; i < sleep; i++)
            {
                Message = $"Starting in {sleep - i}";
                await Task.Delay(1000);
            }

            Message = string.Empty;
            GridTranslationX = 0;
            IsIntroVisible = false;
            stopwatch.Start();
        }


        private async Task StopCollectingEmotivCortexData()
        {
            await participantTaskPageFacade.StopCollectingEmotivCortexDataAsync();
        }
         
        private async Task UserPressedShapeImageAsync(TaskConfigurationShapeImageDto tappedShape)
        {
            if (IsItemTapped)
                return; // Prevent multiple taps during processing

            nrOfClicks++;
            IsItemTapped = true; // Block further taps during this interaction
            IsVisibleLabel = true;
            await gridInteractionService.HandleCellTap(tappedShape, async (item) =>
            {
                if (item.ShapeImageDtoId == TaskConfigurationDto.SolutionShapeImageDtoId)
                {
                    stopwatch.Stop();
                    await participantTaskPageFacade.StopCollectingGazeDataAsync();
                    await StopCollectingEmotivCortexData();
                    var elapsedTime = stopwatch.Elapsed;
                    Message = $"Correct answer given in {elapsedTime.TotalSeconds:F2} seconds, {nrOfClicks} click(s).";
                    IsLoading = true;
                    var results = await SaveTaskResults(elapsedTime, nrOfClicks, pathToEmotivCortexOutputFolder, emotivControlPanelViewModel.StreamOptions, eyeTrackerControlPanelViewModel.IsConnected);

                    if (!results.All(r => r.Success))
                    {
                        var error = string.Join("\n", results.Where(r => !r.Success).Select(r => r.Message));
                        await displayAlertDialogService.DisplayAlertAsync("Error", $"The results could not be saved due to the following errors:\n{error}", "OK");
                    }
                        await NavigateBackAsync();
                    ResetParticipantTaskPage();
                    IsLoading = false;

                }
                else
                {
                    Message = $"Incorrect shape! Please try again.";
                }

            });

           
            IsItemTapped = false;
        }

        private void ResetParticipantTaskPage()
        {
            Message = string.Empty;
            GridTranslationX = 5000; 
            IsVisibleLabel = false;
            nrOfClicks = 0;
        }

        public async Task<List<OperationResult>> SaveTaskResults(TimeSpan duration, int nrOfClicks, string pathToEmotivCortexOutputFolder, IEnumerable<EmotivStreamOption> streamsSelected, bool eyeTrackerDetected)
        {
            List<OperationResult> results = new();
            if (ParticipantId == null || ExperimentId == Guid.Empty)
            {
                results.Add(OperationResult.FailureResult("ParticipantId or ExperimentId is null. Cannot save task results."));
                return results;

            }
            return await participantTaskPageFacade.SaveTaskResultsAsync(ExperimentId, ParticipantId.Value, TaskConfigurationId,ParticipantTaskId, WindowWidth, WindowHeight, duration, nrOfClicks, TaskConfigurationDto, pathToEmotivCortexOutputFolder, streamsSelected, eyeTrackerDetected);
        }


        private async Task NavigateBackAsync()
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                var navigationParams = new Dictionary<string, object>
        {
            { "IsTaskCompleted", "true" },  
            { "TaskId", TaskConfigurationDto.TaskConfigurationDtoId.ToString() }
        };
                await Shell.Current.GoToAsync("..", navigationParams);
            });
        }



    }
}
