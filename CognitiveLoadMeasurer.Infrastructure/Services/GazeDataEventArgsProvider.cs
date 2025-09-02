using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Mappers.Interfaces;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using Tobii.Research;

namespace CognitiveLoadMeasurer.Infrastructure.Services
{
    public class GazeDataEventArgsProvider : IGazeDataProvider
    {
        private readonly List<GazeDataEventArgs> _liveGazeData;
        private readonly ITobiiGazeDataMapper _mapper;
        private readonly IAppLogger appLogger;

        public GazeDataEventArgsProvider(List<GazeDataEventArgs> liveGazeData, ITobiiGazeDataMapper mapper, IAppLogger appLogger)
        {
            _liveGazeData = liveGazeData;
            _mapper = mapper;
            this.appLogger=appLogger;
        }

        public Task<OperationResult<IEnumerable<GazeVisualizationData>>> GetCombinedGazeDataAsync(double screenWidth, double screenHeight)
        {
            throw new NotImplementedException();
        }

        public Task<OperationResult<IEnumerable<GazeVisualizationData>>> GetGazeDataAsync(double screenWidth, double screenHeight)
        {
            try
            {
                IEnumerable<GazeVisualizationData> gazeCollection = _mapper.Map(_liveGazeData, screenWidth, screenHeight);
                if (gazeCollection == null)
                {
                    appLogger.LogError("Failure creating GazeVisualizationData.");
                    return Task.FromResult(OperationResult<IEnumerable<GazeVisualizationData>>.FailureResult("Failure creating GazeVisualizationData."));
                }
                else
                {
                    appLogger.LogInfo($"Successfully created collection GazeVisualizationData with {gazeCollection.Count()} samples.");
                    return Task.FromResult(OperationResult<IEnumerable<GazeVisualizationData>>.SuccessResult(gazeCollection));
                }
            }
            catch (Exception ex)
            {
                appLogger.LogFatal($"An error occurred: {ex.Message}");
                return Task.FromResult(OperationResult<IEnumerable<GazeVisualizationData>>.FailureResult($"An error occurred: {ex.Message}"));
            }
        }

    }
}
