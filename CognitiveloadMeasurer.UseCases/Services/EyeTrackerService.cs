using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using System.Diagnostics;
using Tobii.Research;

namespace CognitiveLoadMeasurer.UseCases.Services;
//Separation of Concerns
//Low-Level(Collector) :
//Your IEyeTrackerDataCollector(implemented in EyeTrackerDataCollector) is responsible solely for interfacing with the hardware.It subscribes to the IEyeTracker events and exposes its own GazeDataCollected event. It stays stateless regarding business logic.

//High-Level (Service):
//Your EyeTrackerService orchestrates the use of the low-level collector by subscribing to its event and then propagating the data through its own GazeDataCollected event. It also handles additional higher-level responsibilities like checking the tracker’s status and launching calibrations.
//Is This Mixing?
//In a layered architecture, it’s normal—and often necessary—for a higher-level component to depend on a lower-level one. What’s important is that the responsibilities remain separated:

//The collector remains focused on hardware communication.
//The service acts as a coordinator or mediator, ensuring that events are forwarded to the rest of your application without exposing low-level details.

//Considerations
//Subscription Management:
//Your use of a flag (_isSubscribed) to manage event subscriptions in the service is a pragmatic solution to avoid duplicate subscriptions.
//Responsibility Clarity:
//Make sure that any business logic (e.g., session handling, calibration workflows, or error handling) stays within the service or another appropriate layer, not in the low-level collector.This way, the collector remains agnostic to how the data is used.

//Further Decoupling:
//If you feel the service is becoming too “aware” of the low-level details, you could consider adding another abstraction layer or using dependency inversion.However, in your current context, the service appears to be a reasonable mediator.
public class EyeTrackerService : IEyeTrackerService
{
    private readonly IEyeTrackerStatusService _status;
    private readonly IEyeTrackerDataCollector _collector;
    private readonly IEyeTrackerCalibrationLauncher _calibration;
    private bool _isSubscribed = false;
    public event Action<GazeDataEventArgs> GazeDataCollected;

    public EyeTrackerService(
        IEyeTrackerStatusService status,
        IEyeTrackerDataCollector collector,
        IEyeTrackerCalibrationLauncher calibration)
    {
        _status = status;
        _collector = collector;
        _calibration = calibration;
    }

    private IEyeTracker eyeTracker;


    public async Task<EyeTrackerStatusResult> GetStatusAsync()
    {
        return await _status.CheckConnectionAsync();
    }

    //public void StartDataCollection(IEyeTracker eyeTracker)
    //{
    //     _collector.StartCollectingGazeData(eyeTracker);
    //}

    public void StartDataCollection(IEyeTracker eyeTracker)
    {
        if (!_isSubscribed)
        {
            _collector.GazeDataCollected += OnGazeDataCollected;
            _isSubscribed = true;
        }
        this.eyeTracker = eyeTracker;
        _collector.StartCollectingGazeData(this.eyeTracker);
    }



    public void StopDataCollection()
    {
        _collector.StopCollectingGazeData(this.eyeTracker);
        if (_isSubscribed)
        {
            _collector.GazeDataCollected -= OnGazeDataCollected;
            _isSubscribed = false;
        }
        Debug.WriteLine("Stopped collecting gaze data.");
    }

    private void OnGazeDataCollected(GazeDataEventArgs gazeData)
    {
        if (gazeData != null)
        {
            GazeDataCollected?.Invoke(gazeData);
        }
        else
        {
            Debug.WriteLine($"Unable to read GazeData at {DateTime.Now}");
        }
    }

    public Task CalibrateAsync(Uri uriAddress) => _calibration.CalibrateEyeTrackerAsync(uriAddress);

}
