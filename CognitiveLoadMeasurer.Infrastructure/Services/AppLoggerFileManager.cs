using CognitiveloadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.Domain;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using Serilog;
using System.IO.Compression;

public class AppLoggerFileManager : IAppLoggerFileManager
{
    public AppLoggerFileManager(IFileDirectoryManager fileDirectoryManager)
    {
        this.fileDirectoryManager=fileDirectoryManager;
    }

    private const string LogFilePrefix = CoreConstants.AppName;
    private readonly IFileDirectoryManager fileDirectoryManager;

    public async Task<OperationResult<string>> CreateLogArchiveAsync(string folderPath)
    {
        try
        {
            var outputPathResult = fileDirectoryManager.EnsureDirectoryCreated(folderPath);
            if (!outputPathResult.Success)
                return OperationResult<string>.FailureResult(outputPathResult.Message);

            var safeTempPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                $"logs_{DateTime.Now:yyyyMMdd_HHmmss}.zip"
            );
            Log.Information("Creating log archive...");
            Log.CloseAndFlush(); // flush before exporting
            var logsDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var logFiles = Directory.GetFiles(logsDir, $"{LogFilePrefix}*.log");
            if (logFiles.Length == 0)
                return OperationResult<string>.FailureResult("No log files found.");

            // Create the zip archive in localAppData first before move
            using (var zip = ZipFile.Open(safeTempPath, ZipArchiveMode.Create))
            {
                foreach (var file in logFiles)
                {
                    zip.CreateEntryFromFile(file, Path.GetFileName(file));
                }
            }

            var userZipPath = Path.Combine(folderPath, Path.GetFileName(safeTempPath));
            File.Copy(safeTempPath, userZipPath, overwrite: true);
            return OperationResult<string>.SuccessResult(userZipPath);
        }
        catch (Exception ex)
        {
            // fallback if Serilog is flushed/closed
            var fallback = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "log-archive-error.txt"
            );

            File.WriteAllText(fallback, $"Failed to create log archive: {ex}");
            return OperationResult<string>.FailureResult(fallback);
        }
    }
}
