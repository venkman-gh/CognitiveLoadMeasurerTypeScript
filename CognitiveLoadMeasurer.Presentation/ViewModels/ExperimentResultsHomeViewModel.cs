using CognitiveloadMeasurer.UseCases.Models.Dtos;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsHomePage.Facade;
using CognitiveLoadMeasurer.Presentation.Helpers;
using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.Views;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Reflection;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{
    public partial class ExperimentResultsHomeViewModel : BaseViewModel
    {
        public Guid experimentId { get; set; }
        [ObservableProperty]
        private ExperimentDto experimentDto;
        [ObservableProperty]
        private string title;
        private List<ParticipantTaskFlatExportDto> allTasksList { get; set; } = new List<ParticipantTaskFlatExportDto>();
        public ObservableCollection<ParticipantTaskFlatExportDto> AllTasks { get; set; } = new ObservableCollection<ParticipantTaskFlatExportDto>();
        public ObservableCollection<ParticipantTaskFlatExportDto> FilteredTasks { get; set; } = new ObservableCollection<ParticipantTaskFlatExportDto>();


        [ObservableProperty] private List<string> allParticipants = new();
        [ObservableProperty] private List<string> allTaskNumbers = new();

        [ObservableProperty] private string? selectedParticipant;
        [ObservableProperty] private string? selectedTaskNr;
        [ObservableProperty] private double? minDurationSeconds;
        [ObservableProperty] private double? maxDurationSeconds;
        [ObservableProperty] private int? minClicks;
        [ObservableProperty]
        private bool isEnabled = true;

        private readonly IExperimentResultsHomePageFacade experimentResultsHomePageFacade;
        private readonly IDisplayAlertDialogService displayAlertDialogService;

        public ExperimentResultsHomeViewModel(
            IExperimentResultsHomePageFacade experimentResultsHomePageFacade,
            IDisplayAlertDialogService displayAlertDialogService,
            AppWindowService appWindowService
            ) : base(appWindowService)
        {
            this.experimentResultsHomePageFacade=experimentResultsHomePageFacade;
            this.displayAlertDialogService=displayAlertDialogService;
        }

        partial void OnSelectedParticipantChanged(string? value) => ApplyFilters();
        partial void OnSelectedTaskNrChanged(string? value) => ApplyFilters();
        partial void OnMinDurationSecondsChanged(double? value) => ApplyFilters();
        partial void OnMaxDurationSecondsChanged(double? value) => ApplyFilters();
        partial void OnMinClicksChanged(int? value) => ApplyFilters();

        private void ApplyFilters()
        {
            var result = AllTasks.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SelectedParticipant) && SelectedParticipant != "-- All --")
                result = result.Where(t => t.ParticipantName == SelectedParticipant);

            if (!string.IsNullOrWhiteSpace(SelectedTaskNr) && SelectedTaskNr != "-- All --")
                result = result.Where(t => t.TaskNr == SelectedTaskNr);


            if (MinDurationSeconds is not null)
                result = result.Where(t => t.Duration.TotalSeconds >= MinDurationSeconds.Value);

            if (MaxDurationSeconds is not null)
                result = result.Where(t => t.Duration.TotalSeconds <= MaxDurationSeconds.Value);

            if (MinClicks is not null)
                result = result.Where(t => t.NrOfClicks >= MinClicks.Value);

            MainThread.BeginInvokeOnMainThread(() =>
            {
                FilteredTasks.Clear();
                foreach (var item in result)
                {
                    FilteredTasks.Add(item);
                }

             

            });
        }




        public async Task LoadDataAsync(Guid expId)
        {
            experimentId = expId;
            await GetExperimentAsync();
            await GetResultsForExperimentAsync();
        }



        public async Task GetExperimentAsync()
        {
            var expDtoResult = await experimentResultsHomePageFacade.GetExperimentDtoAsync(experimentId);
            if (!expDtoResult.Success)
                await displayAlertDialogService.DisplayAlertAsync("Error", $"{expDtoResult.Message}", "OK");
            ExperimentDto = expDtoResult.Data;
            Title = $"Experiment results for experiment {ExperimentDto.Title}";
        }

        public async Task GetResultsForExperimentAsync()
        {
            var expResults = await experimentResultsHomePageFacade.GetResultsForExperiment(experimentId);
            if (!expResults.Success)
            {
                await displayAlertDialogService.DisplayAlertAsync("Error", $"{expResults.Message}", "OK");
                return;
            }

            foreach (var r in expResults.Data)
            {
                Debug.WriteLine($"Actual object type: {r.GetType().FullName}");
            }


            allTasksList = expResults.Data;
            AllParticipants = new List<string> { "-- All --" }
                .Concat(allTasksList.Select(t => t.ParticipantName).Distinct())
                .ToList();

            AllTaskNumbers = new List<string> { "-- All --" }
                .Concat(allTasksList.Select(t => t.TaskNr).Distinct())
                .ToList();


            if (expResults.Data.Any())
            {
                var sortedResults = expResults.Data.OrderBy(r => r.TaskNr).ToList();
                AllTasks.Clear();

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    foreach (var r in sortedResults)
                    {
                        AllTasks.Add(r);
                    }

                    ApplyFilters();
                });
            }
            else
            {
                AllTasks.Clear();
                FilteredTasks.Clear();
            }
        }





        [RelayCommand]
        private async Task RowTapped(object e)
        {
            if (e is SelectionChangedEventArgs args &&
                args.CurrentSelection.FirstOrDefault() is ParticipantTaskFlatExportDto task)
            {
                await GoToTaskConfigurationPageAsync(task.TaskId);
            }
        }


        public async Task GoToTaskConfigurationPageAsync(Guid taskId)
        {
            var navigationParams = new Dictionary<string, object>
            {
                { "taskId", taskId.ToString() },
                { "experimentId", experimentId.ToString() },
                { "isEnabledSave", false.ToString() }, //makes sure a taskConfig cannot be changed and saved by the user when navigated from this page
                
            };

            var route = $"{nameof(TaskConfigurationPage)}";
            await Shell.Current.GoToAsync(route, navigationParams);
        }


        public async Task ExportResultsToCsvAsync()
        {
            IsEnabled = false;
            await Task.Delay(300);
            var result = await experimentResultsHomePageFacade.ExportResultsToCsvAsync(allTasksList, ExperimentDto.Title);
            IsEnabled = true;
            if (!result.Success)
                await displayAlertDialogService.DisplayAlertAsync("Error", $"{result.Message}", "OK");
            else
                await displayAlertDialogService.DisplayAlertAsync("Success", $"{result.Message}", "OK");
        }

    }
}