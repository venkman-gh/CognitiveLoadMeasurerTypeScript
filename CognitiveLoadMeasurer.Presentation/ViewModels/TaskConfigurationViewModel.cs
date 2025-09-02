using CognitiveloadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.Domain;
using CognitiveLoadMeasurer.Domain.Helpers;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Presentation.Mappers;
using CognitiveLoadMeasurer.Presentation.Models;
using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.Presentation.Views;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPage.Facade;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{
    public partial class TaskConfigurationViewModel : BaseViewModel, IQueryAttributable
    {
        private Guid experimentId;
        private Guid taskConfigurationId;
        [ObservableProperty]
        private string nr;
        [ObservableProperty]
        private ExperimentDto experimentDto;
        [ObservableProperty]
        private int rows = 10;
        [ObservableProperty]
        private int columns = 10;
        [ObservableProperty]
        private int solutionRow;
        [ObservableProperty]
        private int solutionColumn; 
        [ObservableProperty]
        private string description;
        [ObservableProperty]
        private double complexityScore;
        [ObservableProperty]
        private string hexBackgroundColor = CoreConstants.DefaultHexBackgroundColor;
        [ObservableProperty]
        private bool isAnimationEnabled;
        [ObservableProperty]
        private bool isEnabledSave;
        [ObservableProperty]
        private double rotationSpeed = 0;
        [ObservableProperty]
        private bool rotateClockwise = true;
        [ObservableProperty]
        private bool isVisibleListView;
        private List<Guid> selectedGuids ;
        private TaskConfigurationDto taskConfigurationDto { get; set; }
        [ObservableProperty]
        private ObservableCollection<TaskConfigurationShapeImageViewModelItem> selectedTaskConfigurationShapeImageViewModelItems = new();

        [ObservableProperty]
        private TaskConfigurationShapeImageViewModelItem selectedSolutionTaskConfigurationShapeImageViewModelItem;

        public ObservableCollection<MunznerRankingMetadata> AvailableMunznerRankings { get; }

        [ObservableProperty]
        private ObservableCollection<SelectableMunznerRanking> selectedMunznerRankings;

        // private readonly IFilePickerService filePickerService;
        private readonly IDisplayAlertDialogService displayAlertDialogService;
        private readonly ITaskConfigurationPageFacade taskConfigurationPageFacade;
        private readonly IPageCacheService pageCacheService;
        private readonly IGridCacheService gridCacheService;
        private readonly AppWindowService appWindowService;
        private readonly IMunznerRankingSerializer munznerRankingSerializer;

        //   private readonly ITaskConfigurationPreviewPageFacade taskConfigurationPreviewPageFacade;

        public TaskConfigurationViewModel
            (
                IDisplayAlertDialogService displayAlertDialogService,
                ITaskConfigurationPageFacade taskConfigurationPageFacade,
                IPageCacheService pageCacheService,
                IGridCacheService gridCacheService,
                AppWindowService appWindowService,
                IMunznerRankingSerializer munznerRankingSerializer
                ) : base(appWindowService)

        {
          //  this.filePickerService=filePickerService;
            this.displayAlertDialogService=displayAlertDialogService;
            this.taskConfigurationPageFacade=taskConfigurationPageFacade;
            this.pageCacheService=pageCacheService;
            this.gridCacheService=gridCacheService;
            this.appWindowService=appWindowService;
            this.munznerRankingSerializer=munznerRankingSerializer;
            SelectedMunznerRankings = new ObservableCollection<SelectableMunznerRanking>
            {new SelectableMunznerRanking(displayAlertDialogService){ Selected = MunznerRankingHelper.AllWithPlaceholder.First()  }
            };
            AvailableMunznerRankings =  new(MunznerRankingHelper.AllWithPlaceholder);

        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("experimentId", out var id))
            {
                if (Guid.TryParse(id as string, out Guid experimentId))
                {
                    this.experimentId = experimentId;
                }
            }
            if (query.TryGetValue("taskConfigNr", out var task_config_nr))
            {
                if (int.TryParse(task_config_nr as string, out int taskConfigNr))
                {
                    Nr = (taskConfigNr + 1).ToString();
                }
            }

            if (query.TryGetValue("isEnabledSave", out var isEnabledSave))
            {
                if (bool.TryParse(isEnabledSave as string, out bool isenabledsave))
                {
                    IsEnabledSave = isenabledsave;
                }
            }

            if (query.TryGetValue("taskId", out var task_id))
            {
                if (Guid.TryParse(task_id as string, out Guid taskId))
                {
                    this.taskConfigurationId = taskId;
                }
            }

            if (query.TryGetValue("selectedGuids", out var guidsParam)) //Contains the selected id's of the ShapeImages
            {
                if (guidsParam is string guidsString && !string.IsNullOrWhiteSpace(guidsString))
                {
                    selectedGuids = guidsString
                        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(Guid.Parse)
                        .ToList();
                }
            }

        }



        [RelayCommand(CanExecute = nameof(CanAddRanking))]
        private void AddRanking()
        {
            SelectedMunznerRankings.Add(new SelectableMunznerRanking(displayAlertDialogService)
            {
                Selected = MunznerRankingHelper.AllWithPlaceholder.First()
            });

            AddRankingCommand.NotifyCanExecuteChanged();
        }

        private bool CanAddRanking() => SelectedMunznerRankings.Count < 10;

        [RelayCommand]
        private void RemoveRanking(SelectableMunznerRanking ranking)
        {
            if (SelectedMunznerRankings.Contains(ranking))
            {
                SelectedMunznerRankings.Remove(ranking);
                AddRankingCommand.NotifyCanExecuteChanged();
            }
        }

        private bool AreAllRankingsValid()
        {
            return SelectedMunznerRankings.All(r =>
                r.Selected != null && r.Selected.Value != (MunznerRanking)(-1));
        }


        // public async Task LoadDataAsync(double usableAppHeight)
        public async Task LoadDataAsync()
        {
            //  this.usableAppHeight = usableAppHeight;
            var expDtoResult = await taskConfigurationPageFacade.GetExperimentDtoAsync(experimentId);
            if (!expDtoResult.Success)
            {
                await displayAlertDialogService.DisplayAlertAsync("Error", $"{expDtoResult.Message}", "OK");
                return;
            }
            ExperimentDto = expDtoResult.Data;

            // Three entries to this method;
            // 1. The user navigates from ExperimentDetail to TaskConfigurationPage to fill in a new TaskConfiguration. In this case, the taskConfigurationId is empty
            // 2. the user selects an existing taskconfiguration on the ExperimentDetailPage. Now the guid of the TaskConfig is passed as parameter and passed to AllShapeImagesPage 
            if (taskConfigurationId != Guid.Empty)
            {
                await GetTaskConfigurationDtoAsync();
            }
            // 3. The user navigates back from the AllShapeImagesPage with selected images. Now we need to lookup the ShapeImageDtos based on selected guids
            if (selectedGuids != null && selectedGuids.Count > 0)
            {
                await GetShapeImageDtosFromSelectedGuidsAsync();
            }

            if (SelectedTaskConfigurationShapeImageViewModelItems !=null && SelectedTaskConfigurationShapeImageViewModelItems.Any())
            {
                IsVisibleListView = true;
            } else
            {
                IsVisibleListView = false;
            }
        }

        private async Task GetTaskConfigurationDtoAsync()
        {
            if (taskConfigurationId != Guid.Empty )
            {
                var tDto = await taskConfigurationPageFacade.GetTaskConfigurationDtoAsync(taskConfigurationId);
                taskConfigurationDto = tDto.Data;
                if (taskConfigurationDto != null)
                {
                    Nr = taskConfigurationDto.Nr;
                    Description = taskConfigurationDto.Description;
                    HexBackgroundColor = taskConfigurationDto.HexBackgroundColor;
                    Rows = taskConfigurationDto.Rows;
                    Columns = taskConfigurationDto.Columns;
                    SolutionColumn = taskConfigurationDto.SolutionColumn;
                    SolutionRow = taskConfigurationDto.SolutionRow;
                    IsAnimationEnabled = taskConfigurationDto.EnableAnimation;
                    await InitializeSelectableMunznerRankingsAsync(taskConfigurationDto.MunznerRankingCsv);
                    if (taskConfigurationDto.TaskConfigurationShapeImageDtos != null)
                    {
                        await MainThread.InvokeOnMainThreadAsync(() =>
                        {
                            SelectedTaskConfigurationShapeImageViewModelItems = new ObservableCollection<TaskConfigurationShapeImageViewModelItem>(
                                taskConfigurationDto.TaskConfigurationShapeImageDtos
                                    .OrderBy(tcs => tcs.TaskConfigurationDto.Nr)
                                    .Select(tcs => new TaskConfigurationShapeImageViewModelItem(tcs))
                            );

                        });
                        if (taskConfigurationDto.SolutionShapeImageDto != null)
                        {
                            SelectedSolutionTaskConfigurationShapeImageViewModelItem = SelectedTaskConfigurationShapeImageViewModelItems
                                .FirstOrDefault(x => x.TaskConfigurationShapeImageDto.ShapeImageDtoId  == taskConfigurationDto.SolutionShapeImageDtoId);
                        }
                    }
                }
            }
        }




        private async Task InitializeSelectableMunznerRankingsAsync(string csv)
        {
            //This is a workaround to make sure the UI is done rendering and the picker is ready for assignment
            var selectedEnums = munznerRankingSerializer.Deserialize(csv);
            var mapped = MunznerRankingMapper.ToSelectableWithDelayedSelection(
                selectedEnums,
                AvailableMunznerRankings,
                displayAlertDialogService);

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                SelectedMunznerRankings.Clear();
                foreach (var item in mapped)
                {
                    SelectedMunznerRankings.Add(item);
                }
            });
        }


    


        private async Task GetShapeImageDtosFromSelectedGuidsAsync()
        {
            var selectedShapeImageDtos = await taskConfigurationPageFacade.GetSelectedShapeImageDtosAsync(selectedGuids);
            var taskConfigShapeImageDtos = taskConfigurationPageFacade.GetTaskConfigurationShapeImageDtos(taskConfigurationId, selectedShapeImageDtos.Data, 0, true, false);
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                SelectedTaskConfigurationShapeImageViewModelItems = new ObservableCollection<TaskConfigurationShapeImageViewModelItem>(
                    taskConfigShapeImageDtos.Data
                 //   .OrderBy(tcs => tcs.TaskConfigurationDto.Nr) //we cannot order yet because a new TaskConfiguration object which has not been saved yet has no Guid and there no Dto
                    .Select(dto => new TaskConfigurationShapeImageViewModelItem(dto))
                );
            });
        }



        [RelayCommand]
        public async Task GoToAllShapeImagesAsync()
        {
            string guidParameter = string.Join(",",
                SelectedTaskConfigurationShapeImageViewModelItems?
                    .Select(vm => vm.TaskConfigurationShapeImageDto.ShapeImageDto.ShapeImageDtoId)
                    .ToList() ?? new List<Guid>());

            var queryParams = new Dictionary<string, object>
            {
                { "selectedGuids", guidParameter },
                { "isEnabledAddShapesToTask", true.ToString() }
            };

            await Shell.Current.GoToAsync(nameof(AllShapeImagesPage), queryParams);
        }




        [RelayCommand]
        private async Task SaveTaskConfigurationAsync()
        {
            IsEnabledSave = false;
            await Task.Delay(300);
            IsEnabledSave = true;

            if (Rows < 1 || Columns < 1)
            {
                await displayAlertDialogService.DisplayAlertAsync("Warning", "The nr of columns and rows should be larger than 1.", "OK");
                return;
            }
            if (string.IsNullOrEmpty(Description))
            {
                await displayAlertDialogService.DisplayAlertAsync("Warning", "Please fill in a description.", "OK");
                return;
            }
            if (SelectedTaskConfigurationShapeImageViewModelItems.Count < 2)
            {
                await displayAlertDialogService.DisplayAlertAsync("Add images", "Please add at least two images to this task.", "OK");
                return;
            }

            if (!AreAllRankingsValid())
            {
                await displayAlertDialogService.DisplayAlertAsync("Error", "Please fill in Munzner ranking before saving.", "OK");
                return;
            }

            if (ExperimentDto.GridComplexityBaselineSize < 4)
            {
                await displayAlertDialogService.DisplayAlertAsync("Error", "Set the GridComplexityBaselineSize in the experiment to at least 4.", "OK");
                return;
            }
            else

            if (!IsSolutionSelected())
            {
                await displayAlertDialogService.DisplayAlertAsync("Select solution", "Please select the solution of this task.", "OK");
                return;
            } 
     
            if (taskConfigurationId == Guid.Empty)
            {
                taskConfigurationId = Guid.NewGuid();

            }

            foreach (var shape in SelectedTaskConfigurationShapeImageViewModelItems)
            {
                var siDto = shape.TaskConfigurationShapeImageDto.ShapeImageDto;
                await taskConfigurationPageFacade.UpdateShapeImageAsync(siDto);
            }

            List<ShapeImageDto> shapeImageDtos = SelectedTaskConfigurationShapeImageViewModelItems
                .Select(vm => vm.TaskConfigurationShapeImageDto.ShapeImageDto)
                .ToList();

            List<TaskConfigurationShapeImageDto> taskConfigurationShapeImageDtos = new List<TaskConfigurationShapeImageDto>();
            foreach (var tcsViewModelItem in SelectedTaskConfigurationShapeImageViewModelItems)
            {
                var taskConfigShapeImageDto = await taskConfigurationPageFacade.GetTaskConfigurationShapeImageDtoAsync(taskConfigurationId, tcsViewModelItem.TaskConfigurationShapeImageDto.ShapeImageDtoId, tcsViewModelItem.RotationSpeed, tcsViewModelItem.RotateClockwise, tcsViewModelItem.UseOrbit);
                taskConfigurationShapeImageDtos.Add(taskConfigShapeImageDto.Data);
            }

            List<MunznerRanking> selectedMuznerRankings = selectedMunznerRankings
                    .Where(x => x.Selected != null)
                    .Select(x => x.Selected.Value)
                    .ToList();


            var isUpdated = await taskConfigurationPageFacade.SaveOrUpdateTaskConfigurationAsync(ExperimentDto, taskConfigurationId, Nr, Description, HexBackgroundColor, Rows, Columns, taskConfigurationShapeImageDtos, SelectedSolutionTaskConfigurationShapeImageViewModelItem.TaskConfigurationShapeImageDto.ShapeImageDtoId, IsAnimationEnabled, selectedMuznerRankings);
            if (!isUpdated.Success) 
            {
                await displayAlertDialogService.DisplayAlertAsync("Error", $"Unabled to save Taskconfiguration: {isUpdated.Message}");
            }
            //Whenever the user changes a task, the cached page should be removed. 
            gridCacheService.InvalidateGrid(taskConfigurationId); //Whenever the user updates the TaskConfigurationDto, we need to invalidate the grid cache. When there is no cache, this method will do nothing.
            pageCacheService.InvalidatePage(taskConfigurationId);
          
                await NavigateBackAsync();
        }

        private bool IsSolutionSelected()
        {
            if (SelectedSolutionTaskConfigurationShapeImageViewModelItem == null)
            {
                return false;
            }
            return true;
        }


        private async Task NavigateBackAsync()
        {
            await Shell.Current.GoToAsync("..");
        }


      
    }


}
