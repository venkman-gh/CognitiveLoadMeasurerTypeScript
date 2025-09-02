using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Services.Interfaces;
using Tobii.Research;

namespace CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Factories.Interfaces
{
    public interface IGazeDataProviderFactory
    {
        IGazeDataProvider CreateJsonProvider(string jsonFilePath);
        IGazeDataProvider CreateJsonProvider(List<string> jsonFilePath);
        IGazeDataProvider CreateLiveProvider(List<GazeDataEventArgs> liveGazeDataCollection);
        IEyeMovementVisualizationDataProvider CreateEyeMovementProvider(string jsonFilePath);
    }


}
