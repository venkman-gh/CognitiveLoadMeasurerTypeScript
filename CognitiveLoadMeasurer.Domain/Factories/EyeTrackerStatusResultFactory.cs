using CognitiveLoadMeasurer.Domain.Models;
using Tobii.Research;

namespace CognitiveLoadMeasurer.Domain.Factories
{
   //This class is static because 1) Has no dependencies(no services or config needed), 2)Has stateless, pure methods(just return objects based on input)
    public static class EyeTrackerStatusResultFactory
    {
        public static EyeTrackerStatusResult CreateConnected(IEyeTracker tracker)
        {
            return new EyeTrackerStatusResult(
                IsConnected: true,
                Tracker: tracker,
                Message: $"👀 EyeTracker Connected: {tracker.Model}"
            );
        }

        public static EyeTrackerStatusResult CreateNotFound()
        {
            return new EyeTrackerStatusResult(
                IsConnected: false,
                Tracker: null,
                Message: "👀 Eyetracker not found."
            );
        }

        public static EyeTrackerStatusResult CreateError(string message)
        {
            return new EyeTrackerStatusResult(
                IsConnected: false,
                Tracker: null,
                Message: message
            );
        }
    }
}
