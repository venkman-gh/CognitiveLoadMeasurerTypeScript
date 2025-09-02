namespace CognitiveLoadMeasurer.UseCases.Services.Interfaces
{
    public interface IEyeTrackerCalibrationLauncher
    {
        Task CalibrateEyeTrackerAsync(Uri eyeTrackerAddress);
    }
}