using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveloadMeasurer.UseCases.Services.Interfaces
{
    public interface IAppLoggerFileManager
    {
        /// <summary>
        /// Flushes the log and creates a zip archive of recent log files.
        /// Returns the full path to the zip archive.
        /// </summary>
        Task<OperationResult<string>> CreateLogArchiveAsync(string folderPath);
    }
}
