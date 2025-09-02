using CognitiveloadMeasurer.UseCases.Models.Dtos;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsChartsPage.Facade;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;
using CognitiveLoadMeasurer.Presentation.ChartBuilders;
using CognitiveLoadMeasurer.Presentation.Controls;
using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.ViewModels.Charts;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs.Charts;
using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System.Collections.ObjectModel;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{
    public partial class ExperimentResultsChartsViewModel: BaseViewModel
    {
        public Guid experimentId { get; set; }
        [ObservableProperty]
        private ExperimentDto experimentDto;
        private readonly IExperimentResultsChartsPageFacade experimentResultsChartsPageFacade;
        private readonly IDisplayAlertDialogService displayAlertDialogService;
        private readonly IChartBuilder<ScatterChartData> scatterChartBuilder;
        private readonly IChartBuilder<HistogramChartInputDto> histogramChartBuilder;
        [ObservableProperty]
        private string title;
        private List<ParticipantTaskFlatExportDto> participantTaskFlatExportDtos { get; set; } = new List<ParticipantTaskFlatExportDto>();
        public ObservableCollection<ISeries> HistogramSeriesCollection { get; } = new();
        public ObservableCollection<TaskHistogramChartViewModel> AllHistograms { get; } = new();

        [ObservableProperty]
        private Axis[] histogramXAxis;

        [ObservableProperty]
        private Axis[] histogramYAxis;
        public ObservableCollection<ISeries> ScatterSeriesCollection { get; set; } = new();
        [ObservableProperty]
        private Axis[] xAxis;
        [ObservableProperty]
        private Axis[] yAxis;
        [ObservableProperty]
        private string correlationLabel = string.Empty;
        [ObservableProperty]
        private bool isEnabledSave = true;


        public ExperimentResultsChartsViewModel(
            IExperimentResultsChartsPageFacade experimentResultsChartsPageFacade,
            IDisplayAlertDialogService displayAlertDialogService,
            AppWindowService appWindowService,
            IChartBuilder<ScatterChartData> scatterChartBuilder,
            IChartBuilder<HistogramChartInputDto> histogramChartBuilder
            ) : base(appWindowService)
        {
            this.experimentResultsChartsPageFacade=experimentResultsChartsPageFacade;
            this.displayAlertDialogService=displayAlertDialogService;
            this.scatterChartBuilder=scatterChartBuilder;
            this.histogramChartBuilder=histogramChartBuilder;
        }

        public async Task LoadDataAsync(Guid expId)
        {
            experimentId = expId;
            await GetExperimentAsync();
            await GetResultsForExperimentAsync();
            await CreateScatterPlotComplexityVsDurationAsync();
            await CreateAllHistogramsAsync();
        }


        public async Task GetExperimentAsync()
        {
            var expDtoResult = await experimentResultsChartsPageFacade.GetExperimentDtoAsync(experimentId);
            if (!expDtoResult.Success)
                await displayAlertDialogService.DisplayAlertAsync("Error", $"{expDtoResult.Message}", "OK");
            ExperimentDto = expDtoResult.Data;
            Title = $"Experiment results for experiment {ExperimentDto.Title}";
        }

        public async Task GetResultsForExperimentAsync()
        {
            var expResults = await experimentResultsChartsPageFacade.GetResultsForExperiment(experimentId);
            if (!expResults.Success)
            {
                await displayAlertDialogService.DisplayAlertAsync("Error", $"{expResults.Message}", "OK");
                return;
            }
            participantTaskFlatExportDtos = expResults.Data;

        }

        public async Task CreateScatterPlotComplexityVsDurationAsync()
        {
            var chartResult = await experimentResultsChartsPageFacade
                .GetDataForComplexityVsDurationChartForExperimentAsync(participantTaskFlatExportDtos);

            if (!chartResult.Success)
            {
                await displayAlertDialogService.DisplayAlertAsync("Error", $"{chartResult.Message}", "OK");
                return;
            }

            var chart = scatterChartBuilder.Build(chartResult.Data);

            MainThread.BeginInvokeOnMainThread(() =>
            {
                ScatterSeriesCollection.Clear();
                foreach (var series in chart.Series)
                {
                    ScatterSeriesCollection.Add(series);
                }

                XAxis = chart.XAxis;
                YAxis = chart.YAxis;
                CorrelationLabel = chart.CorrelationLabel;
            });
        }

        public async Task CreateAllHistogramsAsync()
        {
            var histoData = experimentResultsChartsPageFacade.GetDataForDurationHistogram(participantTaskFlatExportDtos, binSize: 2, maxBins: 10);
            if (!histoData.Success)
            {
                await displayAlertDialogService.DisplayAlertAsync("Error", histoData.Message, "OK");
                return;
            }

            AllHistograms.Clear();

            // Calculate global max count across all histograms
            int globalMaxCount = histoData.Data
                .SelectMany(dto => dto.Bars)
                .Max(bar => bar.Count);

            double globalYAxisMax = Math.Ceiling(globalMaxCount * 1.1); // Add bin margin

            foreach (var dto in histoData.Data.OrderBy(d => d.TaskNr))
            {
                dto.YAxisMaxLimit = globalYAxisMax; 
                var chart = histogramChartBuilder.Build(dto);

                AllHistograms.Add(new TaskHistogramChartViewModel
                {
                    TaskLabel = dto.TaskNr,
                    Series = new ObservableCollection<ISeries>(chart.Series),
                    XAxis = chart.XAxis,
                    YAxis = chart.YAxis
                });
            }
        }

        public async Task SaveChartAsync(Element chartRoot)
        {
            IsEnabledSave = false;
            var folderTitle = Path.Combine("Charts", "Metrics");
            var outputFolder = GetOutputFolder(folderTitle);
            var chartViews = VisualTreeHelper.FindVisualChildren<BaseChartView>(chartRoot).ToList(); //Find all charts in the element, such as Grid, CollectionView
            foreach (var chart in chartViews)
            {
                var result = await chart.ExportAsync(outputFolder);

                if (!result.Success)
                {
                    await displayAlertDialogService.DisplayAlertAsync("Error", result.Message, "OK");
                    return;
                }
            }
            IsEnabledSave = true;
            await displayAlertDialogService.DisplayAlertAsync("Saved", $"Exported charts to:\n{outputFolder}", "OK");
        }



        public string GetOutputFolder(string folderName)
        {
            return experimentResultsChartsPageFacade.GetOutputFolder(folderName);
        }



    }
}
