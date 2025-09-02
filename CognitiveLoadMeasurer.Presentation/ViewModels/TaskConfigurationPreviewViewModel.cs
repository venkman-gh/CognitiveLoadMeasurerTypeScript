using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPreviewPage.Facade;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{
    public partial class TaskConfigurationPreviewViewModel: ObservableObject, IQueryAttributable
    {
        private readonly ITaskConfigurationPreviewPageFacade taskConfigurationPreviewPageFacade;
        private readonly IGridFactory gridFactory;
        private readonly IGridInteractionService gridInteractionService;
        private readonly IDisplayAlertDialogService displayAlertDialogService;
        private readonly IFullScreenService fullScreenService;
        private readonly IAppLogger appLogger;

        public Guid TaskConfigurationId { get; set; }
        [ObservableProperty]
        private Grid cachedGrid;
        [ObservableProperty]
        private ObservableCollection<ShapeImageDto> gridImages = new ObservableCollection<ShapeImageDto>();
        [ObservableProperty]
        private string message;
        [ObservableProperty]
        private bool isVisible = false;
        [ObservableProperty]
        private bool isVisibleTask;
        [ObservableProperty]
        private bool isEnabled = true;
        [ObservableProperty]
        private bool isLoading;
        [ObservableProperty]
        private TaskConfigurationDto taskConfigurationDto;


        public TaskConfigurationPreviewViewModel
        (
            ITaskConfigurationPreviewPageFacade taskConfigurationPreviewPageFacade,
            IGridFactory gridFactory,
            IGridInteractionService gridInteractionService,
            IDisplayAlertDialogService displayAlertDialogService,
            IFullScreenService fullScreenService,
            IAppLogger appLogger
        )
        {
            this.taskConfigurationPreviewPageFacade=taskConfigurationPreviewPageFacade;
            this.gridFactory=gridFactory;
            this.gridInteractionService=gridInteractionService;
            this.displayAlertDialogService=displayAlertDialogService;
            this.fullScreenService=fullScreenService;
            this.appLogger=appLogger;

        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {

            if (query.TryGetValue("taskConfigurationId", out var taskConfigurationId))
            {
                if (Guid.TryParse(taskConfigurationId as string, out Guid parsedTaskConfigurationId))
                {
                    this.TaskConfigurationId = parsedTaskConfigurationId;
                }
            }
        }

        public void EnterFullScreen() => fullScreenService.EnterFullScreenForCurrentWindow();
        public void ExitFullScreen() => fullScreenService.ExitFullScreenForCurrentWindow();

        public async Task LoadNewTaskAsync()
        {
            IsLoading = true;
            IsVisible = false;
            IsVisibleTask = true;
            var tDto = await taskConfigurationPreviewPageFacade.GetTaskConfigurationDtoAsync(TaskConfigurationId);
            appLogger.LogInfo($"Entering taskConfigurationPreviewPage for TaskConfigurationId {TaskConfigurationId}");

            if (!tDto.Success)
            {
                appLogger.LogError($"Failed to retrieve task from db on taskConfigurationPreviewPage: {tDto.Message}");
                await displayAlertDialogService.DisplayAlertAsync("Error", $"Failed to retrieve task from db: {tDto.Message}");
            } else
            {
                TaskConfigurationDto = tDto.Data;
            }
            IsEnabled = false;
            IsLoading = false;
        }


        public async Task PreloadGridAsync(double appHeight)
        {
            IsLoading = true;

            if (TaskConfigurationDto == null)
            {
                await LoadNewTaskAsync();
            }
            CachedGrid = gridFactory.CreateGrid(TaskConfigurationDto, appHeight, showSolution: false, drawBorder: false, onCellTapped: async (tappedShape) =>
            {
                await UserPressedShapeImageAsync(tappedShape);
            });
            IsLoading = false;
        }


        public async Task UserPressedShapeImageAsync(TaskConfigurationShapeImageDto tappedShape)
        {
            if (tappedShape == null) return;

           // Debug.WriteLine($"User tapped on shape: {tappedShape.FileName}");

            // ✅ Handle tap logic, for example, updating selection
            await gridInteractionService.HandleCellTap(tappedShape, async (item) =>
            {
                // Process user tap event (e.g., show details, update UI, etc.)
                appLogger.LogInfo($"User tabbed on image in taskConfigurationPreviewPage: {item.ShapeImageDto.FileName}");
            });
            await NavigateBack();
        }

        private async Task NavigateBack()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}

