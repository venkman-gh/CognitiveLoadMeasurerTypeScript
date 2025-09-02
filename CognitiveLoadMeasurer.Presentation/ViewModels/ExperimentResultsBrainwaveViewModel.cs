using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsBrainwavePage.Facade;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsChartsPage.Facade;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;
using CognitiveLoadMeasurer.Presentation.ChartBuilders;
using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.ViewModels.Charts;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System.Collections.ObjectModel;
using System.Globalization;
using static SkiaSharp.HarfBuzz.SKShaper;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{
    public partial class ExperimentResultsBrainwaveViewModel : BaseViewModel
    {

        private readonly IExperimentResultsBrainwavePageFacade experimentResultsBrainwavePageFacade;
        private readonly IChartBuilder<LineChartData> lineChartBuilder;
        private readonly IDisplayAlertDialogService displayAlertDialogService;
        private readonly EmotivControlPanelViewModel emotivControlPanelViewModel;

        public Guid experimentId { get; set; }
        [ObservableProperty]
        private ExperimentDto experimentDto;
        [ObservableProperty]
        private string title;
        private LineChartData _fullChartData;
        private List<ParticipantTaskRecordedDataDto> participantTaskRecordedDataDtos { get; set; } = new List<ParticipantTaskRecordedDataDto>();
        public ObservableCollection<LineChartViewModel> AllLineCharts { get; } = new();
        private List<LineChartData> _allFullChartData = new();

        [ObservableProperty]
        private Axis[] xAxis;
        [ObservableProperty]
        private Axis[] yAxis;
        [ObservableProperty]
        private string correlationLabel = string.Empty;
        [ObservableProperty] private bool showTheta = true;
        [ObservableProperty] private bool showAlpha = true;
        [ObservableProperty] private bool showBetaL = true;
        [ObservableProperty] private bool showBetaH = true;
        [ObservableProperty] private bool showGamma = true;



        public ExperimentResultsBrainwaveViewModel(
            IExperimentResultsBrainwavePageFacade experimentResultsBrainwavePageFacade,
            IChartBuilder<LineChartData> lineChartBuilder,
            IDisplayAlertDialogService displayAlertDialogService,
            EmotivControlPanelViewModel emotivControlPanelViewModel,

            AppWindowService appWindowService) : base(appWindowService)
        {
            this.experimentResultsBrainwavePageFacade=experimentResultsBrainwavePageFacade;
            this.lineChartBuilder=lineChartBuilder;
            this.displayAlertDialogService=displayAlertDialogService;
            this.emotivControlPanelViewModel=emotivControlPanelViewModel;
        }


        public async Task LoadDataAsync(Guid expId)
        {
            var expDtoResult = await experimentResultsBrainwavePageFacade.GetExperimentDtoAsync(expId);
            ExperimentDto = expDtoResult.Data;
            var ptrResult = await GetParticipantTaskRecordedDataAsync(expId);
            if (!ptrResult.Success)
            {
                await displayAlertDialogService.DisplayAlertAsync("Error", $"{ptrResult.Message}", "OK");
                return;
            }

            _allFullChartData.Clear();
            AllLineCharts.Clear();

            foreach (var ptr in participantTaskRecordedDataDtos)
            {
                foreach(var emotivStreamPath in ptr.EmotivStreamFilePaths)
                {
                    var chartResult = await experimentResultsBrainwavePageFacade.GetDataForPowerBandsChartAsync(emotivStreamPath, emotivControlPanelViewModel.TimestampFormat);
                    if (!chartResult.Success) continue;

                    _allFullChartData.Add(chartResult.Data);
                }

            }

            RebuildAllChartsFromFilter();
        }


        public async Task GetExperimentAsync()
        {
            var expDtoResult = await experimentResultsBrainwavePageFacade.GetExperimentDtoAsync(experimentId);
            if (!expDtoResult.Success)
                await displayAlertDialogService.DisplayAlertAsync("Error", $"{expDtoResult.Message}", "OK");
            ExperimentDto = expDtoResult.Data;
            Title = $"Brainwave charts for experiment {ExperimentDto.Title}";
        }

        public async Task<OperationResult<List<ParticipantTaskRecordedDataDto>>> GetParticipantTaskRecordedDataAsync(Guid expId)
        {
            var result = await experimentResultsBrainwavePageFacade.GetParticipantTaskRecordedDatasetAsync(expId);
            if(!result.Success)
            {
                return OperationResult<List<ParticipantTaskRecordedDataDto>>.FailureResult(result.Message);
            }
            participantTaskRecordedDataDtos = result.Data;
            return OperationResult<List<ParticipantTaskRecordedDataDto>>.SuccessResult(result.Data);
        }

        private List<string> GetSelectedBands()
        {
            var bands = new List<string>();
            if (ShowTheta) bands.Add("theta");
            if (ShowAlpha) bands.Add("alpha");
            if (ShowBetaL) bands.Add("betaL");
            if (ShowBetaH) bands.Add("betaH");
            if (ShowGamma) bands.Add("gamma");
            return bands;
        }

        private void RebuildAllChartsFromFilter()
        {
            var selectedBands = GetSelectedBands();

            MainThread.BeginInvokeOnMainThread(() =>
            {
                var timestampFormat = emotivControlPanelViewModel.TimestampFormat;

                Func<double, string> labeler = timestampFormat switch
                {
                    TimestampFormat.Iso8601 => v =>
                        DateTimeOffset.FromUnixTimeSeconds((long)v).ToString("HH:mm:ss"),

                    TimestampFormat.UnixMilliseconds => v =>
                        (v / 1000.0).ToString("F1", CultureInfo.InvariantCulture),

                    TimestampFormat.UnixSeconds => v =>
                        v.ToString("F1", CultureInfo.InvariantCulture),

                    TimestampFormat.ElapsedSeconds => v =>
                        v.ToString("F1", CultureInfo.InvariantCulture),

                    TimestampFormat.ElapsedMilliseconds => v =>
                        v.ToString("F0", CultureInfo.InvariantCulture),

                    _ => v => v.ToString("F0", CultureInfo.InvariantCulture)
                };


                AllLineCharts.Clear();

                foreach (var chartData in _allFullChartData)
                {
                    var filteredSeries = chartData.Series
                        .Where(s => selectedBands.Any(b => s.Name.ToLowerInvariant().Contains(b)))
                        .ToList();

                    if (filteredSeries.Count == 0) continue;

                    var minX = filteredSeries.SelectMany(s => s.Points).Min(p => p.X);
                    var maxX = filteredSeries.SelectMany(s => s.Points).Max(p => p.X);
                    var maxY = filteredSeries.SelectMany(s => s.Points).Max(p => p.Y);

                    var chart = new LineChartViewModel
                    {
                        ChartLabel = filteredSeries.First().Name, // or a meaningful label
                        Series = new ObservableCollection<ISeries>(
                            filteredSeries.Select(s => new LineSeries<double>
                            {
                                Name = s.Name,
                                Values = s.Points.OrderBy(p => p.X).Select(p => p.Y).ToList(),
                                GeometrySize = 0
                            })
                        ),
                        XAxis = new[]
                        {
                    new Axis
                    {
                        Name = "Time (s)",
                        MinLimit = minX,
                        MaxLimit = maxX,
                        Labeler = value => value.ToString("F0")
                    }
                },
                        YAxis = new[]
                        {
                    new Axis
                    {
                        Name = "Power (µV²/Hz)",
                        MinLimit = 0,
                        MaxLimit = Math.Ceiling(maxY * 1.1),
                        Labeler = value => value.ToString("F1")
                    }
                }
                    };

                    AllLineCharts.Add(chart);
                }
            });
        }


        // Rebuild chart when checkboxes change
        partial void OnShowThetaChanged(bool value) => RebuildAllChartsFromFilter();
        partial void OnShowAlphaChanged(bool value) => RebuildAllChartsFromFilter();
        partial void OnShowBetaLChanged(bool value) => RebuildAllChartsFromFilter();
        partial void OnShowBetaHChanged(bool value) => RebuildAllChartsFromFilter();
        partial void OnShowGammaChanged(bool value) => RebuildAllChartsFromFilter();

    }


}

