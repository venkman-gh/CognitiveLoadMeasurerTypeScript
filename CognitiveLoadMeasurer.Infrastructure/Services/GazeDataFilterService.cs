using CognitiveloadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Infrastructure.Converters;
using CognitiveLoadMeasurer.Infrastructure.Factories;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using System.Reactive.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using UXI.GazeToolkit;
using UXI.GazeToolkit.Fixations;
using UXI.GazeToolkit.Fixations.VelocityThreshold;
using UXI.GazeToolkit.Interpolation;
using UXI.GazeToolkit.Selection;
using UXI.GazeToolkit.Smoothing;

namespace CognitiveLoadMeasurer.Infrastructure.Services
{
    public class GazeDataFilterService : IGazeDataFilterService
    {
        private readonly IGazeDataService _gazeDataService;
        private readonly IGazeDataFactory _dataFactory;
        private readonly JsonConverter<double> nanConverter;
        private readonly JsonConverter<Point2> gazePoint2DConverter;
        private readonly JsonConverter<Point3> gazePoint3DConverter;
        private readonly JsonConverter<Point3> eyePosition3DConverter;
        private readonly JsonConverter<double> pupilDiameterConverter;
        private readonly IAppLogger appLogger;

        public GazeDataFilterService(
            IGazeDataService gazeDataService, 
            IGazeDataFactory dataFactory,
            JsonConverter<double> nanConverter,
            JsonConverter<Point2> gazePoint2DConverter,
            JsonConverter<Point3> gazePoint3DConverter,
            JsonConverter<Point3> eyePosition3DConverter,
            JsonConverter<double> pupilDiameterConverter,
            IAppLogger appLogger
            )
        {
            _gazeDataService = gazeDataService;
            _dataFactory = dataFactory;
            this.nanConverter=nanConverter;
            this.gazePoint2DConverter=gazePoint2DConverter;
            this.gazePoint3DConverter=gazePoint3DConverter;
            this.eyePosition3DConverter=eyePosition3DConverter;
            this.pupilDiameterConverter=pupilDiameterConverter;
            this.appLogger=appLogger;
        }

        public async Task<OperationResult> ApplyFilterPipelineAsync(string inputPath, string outputPath, GazeFilterOptions options)
        {
            if (string.IsNullOrEmpty(inputPath))
            {
                appLogger.LogError("Input path cannot be empty.");
                return OperationResult.FailureResult("Input path cannot be empty.");
            }
            if (string.IsNullOrEmpty(outputPath))
            {
                appLogger.LogError("Output path cannot be empty.");
                return OperationResult.FailureResult("Output path cannot be empty.");
            }
            var gazeData = await _gazeDataService.LoadGazeDataFromJsonAsync(inputPath);
            var samples = gazeData.Select(_dataFactory.CreateFrom).ToList();

            if (options.FillInGaps)
                samples = FillInGaps(samples, options.MaxGapDurationMs ?? 75);

            if (!string.IsNullOrEmpty(options.EyeSelection))
                samples = SelectEye(samples, options.EyeSelection);

            if (options.Denoise)
                samples = Denoise(samples, options);

            if (options.Frequency)
                CalculateFrequency(samples, options.FrequencyWindow);

            List<EyeMovement> movements = new();

            if (options.Velocity)
            {
                var velocities = CalculateVelocity(samples, options);
                movements = Classify(velocities, options);
            }

            if (options.Merge)
                movements = MergeFixations(movements, options);

            if (options.Discard)
                movements = DiscardShortFixations(movements, options);

            if (movements == null || !movements.Any())
            {
                appLogger.LogError("No movements to serialize.");
                return OperationResult.FailureResult("No movements to serialize.");
            }
            try
            {
                await using var fs = File.Create(outputPath);

                var serializerOptions = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
                };
                serializerOptions.Converters.Add(gazePoint2DConverter);
                serializerOptions.Converters.Add(gazePoint3DConverter);
                serializerOptions.Converters.Add(eyePosition3DConverter);
                serializerOptions.Converters.Add(pupilDiameterConverter);
                serializerOptions.Converters.Add(nanConverter);
                var mappedMovements = movements.Select(EyeMovementMapper.MapToDto).ToList();
                await JsonSerializer.SerializeAsync(fs, mappedMovements, serializerOptions);
            }
            catch (JsonException ex)
            {
                appLogger.LogFatal($"JSON serialization error: {ex.Message}");
                return OperationResult.FailureResult($"JSON serialization error: {ex.Message}");
            }
            catch (Exception ex)
            {
                appLogger.LogFatal($"Unexpected error: {ex.Message}");
                return OperationResult.FailureResult($"Unexpected error: {ex.Message}");
            }
            appLogger.LogInfo($"Filter pipeline applied successfully.");
            return OperationResult.SuccessResult("Filter pipeline applied successfully.");
        }



        private List<GazeData> FillInGaps(List<GazeData> data, int maxGapDurationMs)
        {
            return data
                .ToObservable()
                .FillInGaps(TimeSpan.FromMilliseconds(maxGapDurationMs))
                .ToEnumerable()
                .ToList();
        }

        private List<GazeData> SelectEye(List<GazeData> data, string eye)
        {
            ISingleEyeGazeDataSelector selector = eye.ToLower() switch
            {
                "right" => RightEyeSelector.Instance,
                "strictaverage" => StrictAverageSelector.Instance,
                "average" => AverageSelector.Instance,
                _ => LeftEyeSelector.Instance
            };

            return data.Select(d =>
            {
                var single = selector.SelectSingleEye(d);
                return new GazeData(new EyeData(single), EyeData.Default, single.Timestamp);
            }).ToList();
        }

        private List<GazeData> Denoise(List<GazeData> data, GazeFilterOptions options)
        {
            var strategy = options.DenoiseAlgorithm?.ToLower() switch
            {
                "moving" => NoiseReductionStrategy.MovingAverage,
                "exponential" => NoiseReductionStrategy.Exponential,
                _ => NoiseReductionStrategy.Exponential // default
            };

            var observable = data
                .Select(g => new SingleEyeGazeData(g.LeftEye, g.Timestamp))
                .ToObservable();

            IObservable<SingleEyeGazeData> smoothed = strategy switch
            {
                NoiseReductionStrategy.MovingAverage =>
                    new MovingAverageSmoothingFilter(options.DenoiseWindowSize ?? MovingAverageSmoothingFilter.DEFAULT_WINDOW_SIZE)
                    .Smooth(observable),

                NoiseReductionStrategy.Exponential =>
                    new ExponentialSmoothingFilter(options.DenoiseAlpha ?? ExponentialSmoothingFilter.DEFAULT_ALPHA)
                    .Smooth(observable),

                _ => observable
            };

            return smoothed.ToEnumerable()
                .Select(s => new GazeData(new EyeData(s), EyeData.Default, s.Timestamp))
                .ToList();
        }


        private void CalculateFrequency(List<GazeData> data, int windowMs)
        {
            var window = TimeSpan.FromMilliseconds(windowMs);
            var timestamps = data.Select(d => d.Timestamp).ToList();

            for (int i = 0; i < timestamps.Count; i++)
            {
                var start = timestamps[i];
                var count = timestamps.Count(t => t >= start && t < start + window);
                System.Diagnostics.Debug.WriteLine($"Frequency starting at {start}: {count} samples");
            }
        }

        private List<EyeVelocity> CalculateVelocity(List<GazeData> data, GazeFilterOptions options)
        {
            var observable = data
                .Select(d => new SingleEyeGazeData(d.LeftEye, d.Timestamp))
                .ToObservable();

            var calcOptions = new VelocityCalculationOptions
            {
                DataFrequency = options.VelocityDataFrequency ?? 50,
                TimeWindowHalfDuration = TimeSpan.FromMilliseconds(options.VelocityWindowMs ?? 100)
            };

            return observable.CalculateVelocities(calcOptions).ToEnumerable().ToList();
        }

        private List<EyeMovement> Classify(List<EyeVelocity> velocities, GazeFilterOptions options)
        {
            var threshold = options.VelocityThreshold ?? 100.0;
            return velocities
                .ToObservable()
                .ClassifyMovements(threshold)
                .ToEnumerable()
                .ToList();
        }

        private List<EyeMovement> MergeFixations(List<EyeMovement> movements, GazeFilterOptions options)
        {
            return movements
                .ToObservable()
                .MergeAdjacentFixations(
                    TimeSpan.FromMilliseconds(options.MergeMaxTimeMs ?? 75),
                    options.MergeMaxAngleDeg ?? 0.5
                )
                .ToEnumerable()
                .ToList();
        }

        private List<EyeMovement> DiscardShortFixations(List<EyeMovement> movements, GazeFilterOptions options)
        {
            return movements
                .ToObservable()
                .DiscardShortFixations(TimeSpan.FromMilliseconds(options.DiscardMinDurationMs ?? 100))
                .ToEnumerable()
                .ToList();
        }


    }


    public class VelocityCalculationOptions : IVelocityCalculationOptions
    {
        public int? DataFrequency { get; set; } 
        public TimeSpan TimeWindowHalfDuration { get; set; }
    }

}
