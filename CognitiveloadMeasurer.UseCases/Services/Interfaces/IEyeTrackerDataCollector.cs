using Tobii.Research;


namespace CognitiveLoadMeasurer.UseCases.Services.Interfaces
{
    public interface IEyeTrackerDataCollector
    {
        event Action<GazeDataEventArgs> GazeDataCollected;

        public void StartCollectingGazeData(IEyeTracker eyeTracker);

        public void StopCollectingGazeData(IEyeTracker eyeTracker);
    }
}