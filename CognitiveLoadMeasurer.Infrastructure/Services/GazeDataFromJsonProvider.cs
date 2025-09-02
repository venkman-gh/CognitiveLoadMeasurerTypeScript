using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Mappers.Interfaces;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using System.IO;
using System.Text.Json;
using Tobii.Research;

namespace CognitiveLoadMeasurer.Infrastructure.Services
{
    public class GazeDataFromJsonProvider : IGazeDataProvider
    {
        private readonly IGazeDataService _gazeDataService;
        private readonly ITobiiGazeDataMapper _mapper;
        private readonly string _jsonPath;
        private readonly IAppLogger appLogger;
        private readonly List<string> _jsonPaths;

        public GazeDataFromJsonProvider(IGazeDataService gazeDataService, ITobiiGazeDataMapper mapper, string jsonPath, IAppLogger appLogger)
        {
            _gazeDataService = gazeDataService;
            _mapper = mapper;
            _jsonPath = jsonPath;
            this.appLogger=appLogger;
        }

        public GazeDataFromJsonProvider(IGazeDataService gazeDataService, ITobiiGazeDataMapper mapper, List<string> jsonPaths, IAppLogger appLogger)
        {
            _gazeDataService = gazeDataService;
            _mapper = mapper;
            _jsonPaths = jsonPaths;
        }


        public async Task<OperationResult<IEnumerable<GazeVisualizationData>>> GetGazeDataAsync(double screenWidth, double screenHeight)
        {
            try
            {
                var gazeEvents = await _gazeDataService.LoadGazeDataFromJsonAsync(_jsonPath);
                var visualizationData = _mapper.Map(gazeEvents, screenWidth, screenHeight);

                appLogger.LogInfo($"Successfully created GazeVisualizationData collection from json: {_jsonPath}");
                return OperationResult<IEnumerable<GazeVisualizationData>>.SuccessResult(visualizationData);
            }
            catch (JsonException ex)
            {
                appLogger.LogFatal($"JSON deserialization error in GazeDataFromJsonProvider {ex.Message}");
                return OperationResult<IEnumerable<GazeVisualizationData>>.FailureResult($"JSON deserialization error in GazeDataFromJsonProvider: {ex.Message}");
            }
            catch (Exception ex)
            {
                appLogger.LogFatal($"Unexpected error {ex.Message}");
                return OperationResult<IEnumerable<GazeVisualizationData>>.FailureResult($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<OperationResult<IEnumerable<GazeVisualizationData>>> GetCombinedGazeDataAsync(double screenWidth, double screenHeight)
        {
            var allEvents = new List<GazeDataEventArgs>();

            foreach (var path in _jsonPaths)
            {
                try
                {
                    var gazeEvents = await _gazeDataService.LoadGazeDataFromJsonAsync(path);
                    allEvents.AddRange(gazeEvents);
                }
                catch (JsonException ex)
                {
                    appLogger.LogFatal($"JSON error in '{path}': {ex.Message}");
                    return OperationResult<IEnumerable<GazeVisualizationData>>.FailureResult($"JSON error in '{path}': {ex.Message}");
                }
                catch (Exception ex)
                {
                    appLogger.LogFatal($"Unexpected error in '{path}': {ex.Message}");
                    return OperationResult<IEnumerable<GazeVisualizationData>>.FailureResult($"Unexpected error in '{path}': {ex.Message}");
                }
            }

            var visualizationData = _mapper.Map(allEvents, screenWidth, screenHeight);
            appLogger.LogInfo($"Successfully created GazeVisualizationData collection from json: {_jsonPaths}");
            return OperationResult<IEnumerable<GazeVisualizationData>>.SuccessResult(visualizationData);
        }



    }
}
