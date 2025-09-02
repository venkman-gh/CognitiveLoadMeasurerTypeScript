using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace CognitiveLoadMeasurer.UseCases.Services.Interfaces
{
    public interface ILocalAppSettings //Concrete implementation: MauiAppFolderService
    {
        /// <summary>
        /// Sets the default app output folder on firstrun of the app. This can be overridden by the user
        /// </summary>
        /// <returns></returns>
        string SetDefaultOutputFolder();
        /// <summary>
        /// Set the app output folder for storing experiment data to a location chosen by the user
        /// </summary>
        /// <param name="folderPath"></param>
        /// <returns></returns>
        string SetAppOutputFolder(string folderPath);
        string GetOutputFolder();
        string GetPathToTobiiProEyeTrackerManagerExe();
        void SetPathToTobiiProEyeTrackerManagerExe(string filePath);
        bool SetDefaultPathToTobiiProEyeTrackerManagerExe();
        double GetAppWidthPercentage();
        bool SetAppWidthPercentage(double percentage);
        List<string> GetSelectedEmotivStreams();
        void SaveSelectedEmotivStreams(List<string> keys);
        string GetEmotivClientId();
        void SetEmotivClientId(string clientId);
        string GetEmotivClientSecret();
        void SetEmotivClientSecret(string clientSecret);
        TimestampFormat GetEmotivTimestampFormat();
        void SetEmotivTimestampFormat(TimestampFormat timestampFormat);
        GazeFilterOptions GetGazeFilterOptions();
        void SetGazeFilterOptions(GazeFilterOptions options);
        void SaveSelectedVisualizations(List<Guid> selectedVisualizationIds);
        List<Guid> GetSelectedVisualizations();
    }
}