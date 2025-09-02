using CognitiveLoadMeasurer.Infrastructure.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using System.Diagnostics;
using Tobii.Research;

namespace CognitiveLoadMeasurer.Infrastructure.Services
{
    public class EyeTrackerCalibrationLauncher: IEyeTrackerCalibrationLauncher
    {
        private readonly IAppLogger appLogger;

        public event Action<GazeDataEventArgs> GazeDataCollected;

        public EyeTrackerCalibrationLauncher(IAppLogger appLogger)
        {
            this.appLogger=appLogger;
        }
        public async Task CalibrateEyeTrackerAsync(Uri eyeTrackerAddress)
        {
            string address = ConvertToUpper(eyeTrackerAddress);
            string etmStartupMode = "displayarea";
            string arguments = "--device-address=" + address + " --mode=" + etmStartupMode;

            try
            {
                Process etmProcess = new Process();
                etmProcess.StartInfo.FileName = TobiiSettings.tobiiProEyeTrackerManagerExePath;
                etmProcess.StartInfo.Arguments = arguments;
                etmProcess.StartInfo.UseShellExecute = false;
                etmProcess.StartInfo.RedirectStandardError = true;
                etmProcess.StartInfo.RedirectStandardOutput = true;
                etmProcess.StartInfo.WorkingDirectory = TobiiSettings.tobiiProEyeTrackerManagerPath;

                etmProcess.Start();

                string stdOutput = etmProcess.StandardOutput.ReadToEnd();

                etmProcess.WaitForExit();
                int exitCode = etmProcess.ExitCode;

                if (exitCode == 0)
                {
                    appLogger.LogInfo("Eye Tracker Manager was called successfully!");
                }
                else
                {
                    appLogger.LogError($"Eye Tracker Manager call returned the error code: {exitCode}");
                    foreach (string line in stdOutput.Split(Environment.NewLine.ToCharArray()))
                    {
                        if (line.StartsWith("ETM Error:"))
                        {
                            appLogger.LogError(line);
                        }
                    }
                }

            }
            catch (Exception e)
            {
                appLogger.LogFatal($"Error starting Eye Tracker Manager: {e.Message}");
            }
        }

        private string ConvertToUpper(Uri uri) // It seems that the tobii sdk is reporting an address in lowercase but to call the eyetracker from the cmd we need to use uppercase
        {
            string scheme = uri.Scheme; // e.g., "tobii-prp"
            string host = uri.Host.ToUpper(); // e.g., "TPNA1-030240041933"
            return $"{scheme}://{host}";
        }
    }
}
