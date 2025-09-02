using CognitiveLoadMeasurer.Domain.Models;
using Tobii.Research;

namespace CognitiveLoadMeasurer.UseCases.Services.Interfaces
{
    public interface IEyeTrackerService
    {
        event Action<GazeDataEventArgs> GazeDataCollected;
        void StartDataCollection(IEyeTracker eyeTracker);
        void StopDataCollection();
        Task<EyeTrackerStatusResult> GetStatusAsync();
        Task CalibrateAsync(Uri uriAddress);
    }


}


