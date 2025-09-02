using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using System.Diagnostics;
using Tobii.Research;

namespace CognitiveLoadMeasurer.Infrastructure.Services
{

//Because EyeTrackerDataCollector is a low-level infrastructure class, and it should:
//Handle direct communication with the hardware(Tobii SDK),
//Raise events when something happens(like gaze data arriving),
//Stay stateless and agnostic to the business logic of how that data is used.
//It should not:
//Know who is consuming the data(ViewModel, UseCase, or Recorder),
//Manage when to start or stop processing based on higher-level rules,
//Keep track of multiple subscriptions or control flow like "countdown", "start session", "record to memory".
    public class EyeTrackerDataCollector : IEyeTrackerDataCollector
    {
        private readonly IAppLogger appLogger;

        public event Action<GazeDataEventArgs> GazeDataCollected;

        public EyeTrackerDataCollector(IAppLogger appLogger)
        {
            this.appLogger=appLogger;
        }
        public void StartCollectingGazeData(IEyeTracker eyeTracker)
        {
            if (eyeTracker != null)
            {
                eyeTracker.GazeDataReceived += OnGazeDataReceived;
                eyeTracker.StreamBufferOverflow += OnStreamBufferOverflowOccured;
            }
        }

        public void StopCollectingGazeData(IEyeTracker eyeTracker)
        {
            if (eyeTracker != null)
            {
                eyeTracker.GazeDataReceived -= OnGazeDataReceived;
                eyeTracker.StreamBufferOverflow -= OnStreamBufferOverflowOccured;
            }
        }

        private void OnGazeDataReceived(object sender, GazeDataEventArgs e)
        {
            GazeDataCollected?.Invoke(e);
        }

        private void OnStreamBufferOverflowOccured(object sender, StreamBufferOverflowEventArgs e)
        {
            appLogger.LogError($"Stream buffer overflow at: {e.SystemTimeStamp}");
        }
    }

}
