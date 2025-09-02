using CognitiveLoadMeasurer.Domain.Models;
using System.Text.Json;

namespace CognitiveLoadMeasurer.UseCases.Services.Interfaces
{
    public interface IFileDirectoryManager
    {
        OperationResult EnsureDirectoryCreated(string folderPath);
        public bool FilePathExists(string path);
        Task<OperationResult> DeleteFolderAsync(string folderPath);
        Task<OperationResult> DeleteFileAsync(string filePath);
        string GetFileName(string filePath);
        string GetFolderPath(string filePath);
      //  string SetDefaultOutputFolder();
      //  Task<string> PickFolderAsync();
     //   Task<FileResult> PickFileAsync(PickOptions options);
        bool IsFileInUse(string filePath);
  //      bool CheckFilesExistence(string folderPath);
        string GetJsonFilePath(string folderPath, Func<JsonElement, bool> contentSelector);
        string GetImageFilePath(string folderPath);
        string GetJsonFileName(string folderPath);
        OperationResult SaveCsvToDisk(string path, string content);
    }
}