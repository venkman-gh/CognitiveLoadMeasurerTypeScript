

namespace CognitiveLoadMeasurer.UseCases.EyeTrackerAccess
{
    public class TobiiSettings
    {
        public static string tobiiProEyeTrackerManagerPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Programs", "TobiiProEyeTrackerManager");
        public static string tobiiProEyeTrackerManagerExePath = Path.Combine(tobiiProEyeTrackerManagerPath, "TobiiProEyeTrackerManager.exe");

    }

}

