using CognitiveLoadMeasurer.Domain;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using System.Text.Json;

namespace CognitiveLoadMeasurer.Presentation.Services
{
    public class LocalAppSettings : ILocalAppSettings
    {
        private readonly IFileDirectoryManager fileDirectoryManager;
        private readonly GazeFilterOptions _gazeFilterOptions;
        public GazeFilterOptions GazeFilterOptions => _gazeFilterOptions; // this makes sure that we only need a {get;} and still 


        public LocalAppSettings(IFileDirectoryManager fileDirectoryManager)
        {
            this.fileDirectoryManager=fileDirectoryManager;
            _gazeFilterOptions = GetGazeFilterOptions();
            
        }
        /// <summary>
        /// Sets the default output folder where the app stores the experiment data. This can be overridden by the user.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="IOException"></exception>
        public string SetDefaultOutputFolder()
        {
            string userDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), CoreConstants.DefaultAppOutputFolderName);
            var outputPath = Directory.CreateDirectory(userDirectory);
            if (outputPath.Exists)
            {
                Preferences.Default.Set("OutputFolderPath", outputPath.ToString());
            }
            else
            {
                throw new IOException($"Failed to create output directory: {userDirectory}");
            }
            return outputPath.FullName;
        }

        /// <summary>
        /// Sets the output folder to a path chosen by the user.
        /// </summary>
        /// <param name="folderPath"></param>
        /// <returns></returns>
        /// <exception cref="IOException"></exception>
        public string SetAppOutputFolder(string folderPath)
        {
            if (string.IsNullOrEmpty(folderPath))
            {
                return string.Empty;
            }

            var outputPath = Directory.CreateDirectory(folderPath);
            if (outputPath.Exists)
            {
                Preferences.Default.Set("OutputFolderPath", outputPath.ToString());
            }
            else
            {
                throw new IOException($"Failed to create output directory: {outputPath}");
            }
            return outputPath.FullName;
        }


        public string GetOutputFolder()
        {
            return Preferences.Default.Get("OutputFolderPath", string.Empty);
        }

        public string GetPathToTobiiProEyeTrackerManagerExe()
        {
            return Preferences.Default.Get("TobiiProEyeTrackerManager", string.Empty);
        }

        public void SetPathToTobiiProEyeTrackerManagerExe(string filePath)
        {
             Preferences.Default.Set("TobiiProEyeTrackerManager", filePath);
        }

        public bool SetDefaultPathToTobiiProEyeTrackerManagerExe()
        {
            var defaultPathExists = fileDirectoryManager.FilePathExists(TobiiSettings.tobiiProEyeTrackerManagerExePath);
            if (defaultPathExists)
            {
                Preferences.Default.Set("TobiiProEyeTrackerManager", TobiiSettings.tobiiProEyeTrackerManagerExePath);
            } else
            {
                Preferences.Default.Set("TobiiProEyeTrackerManager", "Tobii Pro EyeTracker Manager not found!");

            }
            return defaultPathExists;
        }

        public double GetAppWidthPercentage()
        {
            var value = (double)Preferences.Default.Get("AppWidthPercentage", 0.0);
            return value;
        }

        public bool SetAppWidthPercentage(double percentage)
        {
            if (percentage > 0 )
            {
                Preferences.Default.Set("AppWidthPercentage", percentage);
                return true;

            }
            return false;
        }

        public List<string> GetSelectedEmotivStreams()
        {
            var json = Preferences.Default.Get("SelectedEmotivStreams", "[]");
            return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
        }

        public void SaveSelectedEmotivStreams(List<string> keys)
        {
            var json = JsonSerializer.Serialize(keys.Distinct());
            Preferences.Default.Set("SelectedEmotivStreams", json);
        }



        public string GetEmotivClientId()
        {
            return Preferences.Default.Get("EmotivClientId", string.Empty);
        }

        public void SetEmotivClientId(string clientId)
        {
            Preferences.Default.Set("EmotivClientId", clientId);
        }

        public string GetEmotivClientSecret()
        {
            return Preferences.Default.Get("EmotivClientSecret", string.Empty);
        }

        public void SetEmotivClientSecret(string clientSecret)
        {
            Preferences.Default.Set("EmotivClientSecret", clientSecret);
        }

        public GazeFilterOptions GetGazeFilterOptions()
        {
            var json = Preferences.Default.Get<string>("GazeFilterOptions", null);
            if (string.IsNullOrEmpty(json))
                return new GazeFilterOptions();

            try
            {
                return JsonSerializer.Deserialize<GazeFilterOptions>(json) ?? new GazeFilterOptions();
            }
            catch
            {
                return new GazeFilterOptions(); // fallback if JSON is corrupted
            }
        }

        public void SetGazeFilterOptions(GazeFilterOptions options)
        {
            var json = JsonSerializer.Serialize(options);
            Preferences.Default.Set("GazeFilterOptions", json);
        }


        public void SaveSelectedVisualizations(List<Guid> selectedVisualizationIds)
        {
            var json = JsonSerializer.Serialize(selectedVisualizationIds);
            Preferences.Default.Set("SelectedVisualizations", json);
        }

        public List<Guid> GetSelectedVisualizations()
        {
            var json = Preferences.Default.Get("SelectedVisualizations", string.Empty);
            return string.IsNullOrEmpty(json)
                ? new List<Guid>()
                : JsonSerializer.Deserialize<List<Guid>>(json) ?? new List<Guid>();
        }

        public TimestampFormat GetEmotivTimestampFormat()
        {
            var saved = Preferences.Default.Get("EmotivTimestampFormat", TimestampFormat.Iso8601.ToString());

            if (Enum.TryParse<TimestampFormat>(saved, out var format))
                return format;

            return TimestampFormat.Iso8601; // fallback
        }


        public void SetEmotivTimestampFormat(TimestampFormat timestampFormat)
        {
            Preferences.Default.Set("EmotivTimestampFormat", timestampFormat.ToString());
        }
    }
}