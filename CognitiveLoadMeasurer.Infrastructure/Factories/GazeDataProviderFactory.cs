using CognitiveLoadMeasurer.Infrastructure.Factories.Interfaces;
using CognitiveLoadMeasurer.Infrastructure.Services;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Mappers.Interfaces;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using Tobii.Research;

namespace CognitiveLoadMeasurer.Infrastructure.Factories
{
    public class GazeDataProviderFactory : IGazeDataProviderFactory
    {
        private readonly IGazeDataService _gazeDataService;
        private readonly IEyeMovementVisualizationFactory eyeMovementVisualizationFactory;
        private readonly ITobiiGazeDataMapper tobiiGazeDataMapper;
        private readonly IAppLogger appLogger;

        public GazeDataProviderFactory(
            IGazeDataService gazeDataService, 
            IEyeMovementVisualizationFactory eyeMovementVisualizationFactory,
            ITobiiGazeDataMapper tobiiGazeDataMapper,
            IAppLogger appLogger
            )
        {
            _gazeDataService = gazeDataService;
            this.eyeMovementVisualizationFactory=eyeMovementVisualizationFactory;
            this.tobiiGazeDataMapper=tobiiGazeDataMapper;
            this.appLogger=appLogger;
        }

        public IEyeMovementVisualizationDataProvider CreateEyeMovementProvider(string jsonFilePath)
        {
            return new EyeMovementVisualizationDataProvider(jsonFilePath, eyeMovementVisualizationFactory, appLogger);
        }

        public IGazeDataProvider CreateJsonProvider(string jsonFilePath)
        {
            return new GazeDataFromJsonProvider(_gazeDataService, tobiiGazeDataMapper, jsonFilePath, appLogger);
        }

        public IGazeDataProvider CreateJsonProvider(List<string> jsonFilePath)
        {
            return new GazeDataFromJsonProvider(_gazeDataService, tobiiGazeDataMapper, jsonFilePath, appLogger);
        }

        public IGazeDataProvider CreateLiveProvider(List<GazeDataEventArgs> liveGazeDataCollection)
        {
            return new GazeDataEventArgsProvider(liveGazeDataCollection, tobiiGazeDataMapper, appLogger);
        }


    }

}
