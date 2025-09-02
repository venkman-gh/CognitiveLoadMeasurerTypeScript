using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsEyeTrackingPage.Facade;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Progress;
using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Services;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{
    public partial class ExperimentResultsEyeTrackingViewModel: BaseViewModel
    {
        public Guid experimentId { get; set; }
        [ObservableProperty]
        private ExperimentDto experimentDto;
        [ObservableProperty]
        private bool isEnabledCreateVisualizations = true;
        [ObservableProperty]
        private bool isLoading;
        [ObservableProperty]
        private string title;
        [ObservableProperty]
        private string progressMessage;
        [ObservableProperty]
        private double progressPercentage;
        [ObservableProperty]
        private bool isToggledCreateAggregatedHeatMap;

        public ObservableCollection<VisualizationSelectionDto> VisualizationSelectionDtos { get; } = new ObservableCollection<VisualizationSelectionDto>();
        private readonly Debouncer debouncer;
        private readonly IDisplayAlertDialogService displayAlertDialogService;
        private readonly IExperimentResultsEyeTrackingPageFacade experimentResultsEyeTrackingPageFacade;

        public ExperimentResultsEyeTrackingViewModel
        (
            Debouncer debouncer,
            IDisplayAlertDialogService displayAlertDialogService,
            AppWindowService appWindowService,
            IExperimentResultsEyeTrackingPageFacade experimentResultsEyeTrackingPageFacade
        ) : base(appWindowService)
        {
            this.debouncer=debouncer;
            this.displayAlertDialogService=displayAlertDialogService;
            this.experimentResultsEyeTrackingPageFacade=experimentResultsEyeTrackingPageFacade;

            experimentResultsEyeTrackingPageFacade.VisualizationProgressUpdated += OnVisualizationProgressUpdated;

        }


        public async Task LoadDataAsync(Guid expId)
        {
            experimentId = expId;
            await GetExperimentAsync();

            await LoadVisualizationsAsync();
        }

        public async Task GetExperimentAsync()
        {
            var expDtoResult = await experimentResultsEyeTrackingPageFacade.GetExperimentDtoAsync(experimentId);
            if (!expDtoResult.Success)
                await displayAlertDialogService.DisplayAlertAsync("Error", $"{expDtoResult.Message}", "OK");
            ExperimentDto = expDtoResult.Data;
            Title = $"Experiment results for experiment {ExperimentDto.Title}";
        }

        private async Task LoadVisualizationsAsync()
        {
            var visSelectionDtos = await experimentResultsEyeTrackingPageFacade.GetSelectedVisualizationsAsync();

            MainThread.BeginInvokeOnMainThread(() =>
            {
                VisualizationSelectionDtos.Clear();
                foreach (var visSelectionDto in visSelectionDtos)
                {
                    VisualizationSelectionDtos.Add(visSelectionDto);
                }
            });
        }

        public void SaveVisualizationSelections()
        {
             experimentResultsEyeTrackingPageFacade.SaveVisualizationSelections(VisualizationSelectionDtos.ToList());
            IsEnabledCreateVisualizations = VisualizationSelectionDtos.Any(v => v.IsSelected);
        }

        public async Task OnSelectionChangedAsync()
        {
            await debouncer.DebounceAsync(async () =>
            {
                SaveVisualizationSelections();
            }, 500); // Debounce interval: 500ms
        }


     
        [RelayCommand]
        private async Task GenerateVisualizationsAsync()
        {
            IsLoading = true;
            IsEnabledCreateVisualizations = false;
            await Task.Delay(300);

            if (ExperimentDto?.ParticipantsInExperimentDto == null)
            {
                IsLoading = false;
                IsEnabledCreateVisualizations = true;
                return;
            }
            if (VisualizationSelectionDtos == null || !VisualizationSelectionDtos.Any())
            {
                IsLoading = false;
                IsEnabledCreateVisualizations = true;
                return;
            }

            ProgressMessage = "Preparing jobs...";

            var jobResult = await experimentResultsEyeTrackingPageFacade.BuildVisualizationJobsAsync(ExperimentDto, VisualizationSelectionDtos.ToList());

            if (!jobResult.Success || jobResult.Data == null || jobResult.Data.Count == 0)
            {
                ProgressMessage = $"No visualizations to generate: {jobResult.Message}";
                return;
            }

            if (IsToggledCreateAggregatedHeatMap)
            {
                var aggregatedHeatmapJobs = await experimentResultsEyeTrackingPageFacade.BuildAggregatedHeatmapVisualizationJobsAsync(experimentDto);
                foreach (var j in aggregatedHeatmapJobs.Data)
                    jobResult.Data.Add(j);
            }

            ProgressMessage = $"Starting generation of {jobResult.Data.Count} visuals...";

            var results = await experimentResultsEyeTrackingPageFacade.ExecuteVisualizationBatchAsync(jobResult.Data);

            var failed = results.Where(r => !r.Success).ToList();
            ProgressMessage = failed.Any()
                ? $"Completed with {failed.Count} errors:\n{string.Join("\n", failed.Select(f => "- " + f.Message))}"
                : "All visualizations completed successfully.";

            IsLoading = false;
            IsEnabledCreateVisualizations = true;

        }


        private void OnVisualizationProgressUpdated(VisualizationProgressReport report)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                ProgressMessage = $"Creating visual {report.Current} of {report.Total} – {report.Status}";
                ProgressPercentage = (double)report.Current / report.Total;
            });
        }

    }
}
