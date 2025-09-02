using Tobii.Research;

namespace CognitiveLoadMeasurer.Domain.Models
{
    public record EyeTrackerStatusResult(
        bool IsConnected,
        IEyeTracker? Tracker,
        string Message
    );

}
