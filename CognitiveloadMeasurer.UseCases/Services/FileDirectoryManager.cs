using CognitiveLoadMeasurer.UseCases.Converters;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.Domain;
using System.Diagnostics;
using System.Text.Json;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Services
{
    public class FileDirectoryManager : IFileDirectoryManager
    {
        private readonly IDisplayAlertDialogService displayAlertDialogService;

        public FileDirectoryManager(IDisplayAlertDialogService displayAlertDialogService)
        {
            this.displayAlertDialogService = displayAlertDialogService;
        }

        public static bool IsValidPath(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            // Special check for UNC paths: they should start with "\\".
            bool isUnc = input.StartsWith(@"\\");

            // Check the entire path for invalid characters.
            if (input.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
            {
                return false;
            }

            // Split the path into segments using both directory separators.
            string[] segments = input.Split(new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < segments.Length; i++)
            {
                string segment = segments[i];

                // For drive-letter paths (like "C:"), skip the invalid file name check.
                if (!isUnc && i == 0 && segment.Length == 2 && char.IsLetter(segment[0]) && segment[1] == ':')
                {
                    continue;
                }

                // Check each segment for invalid file name characters.
                if (segment.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                {
                    return false;
                }
            }

            return true;
        }

        public OperationResult EnsureDirectoryCreated(string folderPath)
        {
            try
            {
                if (!IsValidPath(folderPath))
                {
                    return OperationResult.FailureResult("Invalid folder path.");
                }

                Directory.CreateDirectory(folderPath);

                if (!Directory.Exists(folderPath))
                {
                    return OperationResult.FailureResult($"Failed to create directory at path: {folderPath}");
                }

                return OperationResult.SuccessResult("Folder created successfully.");
            }
            catch (UnauthorizedAccessException ex)
            {
                return OperationResult.FailureResult($"Access denied to folder {folderPath}: {ex.Message}");
            }
            catch (IOException ex)
            {
                return OperationResult.FailureResult($"I/O error at folder {folderPath}: {ex.Message}");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"Unexpected error at folder {folderPath}: {ex.Message}");
            }
        }


        public bool FilePathExists(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            return File.Exists(path);
        }

        public async Task<OperationResult> DeleteFolderAsync(string folderPath)
        {
            string normalizedFolderPath = folderPath.TrimEnd();

            if (!Directory.Exists(normalizedFolderPath))
            {
                var message = $"The folder '{folderPath}' does not exist.";
                Debug.WriteLine(message);
                return OperationResult.FailureResult(message);
            }

            List<string> errorMessages = new List<string>();

            try
            {
                await Task.Run(() =>
                {
                    foreach (string file in Directory.GetFiles(normalizedFolderPath, "*", SearchOption.AllDirectories))
                    {
                        try
                        {
                            File.Delete(file);
                        }
                        catch (IOException)
                        {
                            errorMessages.Add($"File '{file}' is in use and could not be deleted.");
                            Debug.WriteLine($"File '{file}' is in use and could not be deleted.");
                        }
                        catch (UnauthorizedAccessException)
                        {
                            errorMessages.Add($"No permission to delete file '{file}'.");
                            Debug.WriteLine($"No permission to delete file '{file}'.");
                        }
                    }

                    foreach (string dir in Directory.GetDirectories(normalizedFolderPath, "*", SearchOption.AllDirectories))
                    {
                        try
                        {
                            if (Directory.Exists(dir) && !Directory.EnumerateFileSystemEntries(dir).Any())
                            {
                                Directory.Delete(dir);
                            }
                        }
                        catch (IOException)
                        {
                            errorMessages.Add($"Directory '{dir}' is in use and could not be deleted.");
                            Debug.WriteLine($"Directory '{dir}' is in use and could not be deleted.");
                        }
                    }

                    try
                    {
                        Directory.Delete(normalizedFolderPath, false);
                    }
                    catch (IOException)
                    {
                        errorMessages.Add($"Folder '{folderPath}' is in use and could not be deleted.");
                        Debug.WriteLine($"Folder '{folderPath}' is in use and could not be deleted.");
                    }
                });

                Console.WriteLine($"Attempted to delete folder '{folderPath}' and its contents.");

                if (errorMessages.Any())
                {
                    string aggregatedMessage = string.Join(Environment.NewLine, errorMessages);
                    return OperationResult.FailureResult(aggregatedMessage);
                }

                return OperationResult.SuccessResult($"Folder '{folderPath}' deleted successfully.");
            }
            catch (Exception ex)
            {
                var message = $"An unexpected error occurred while deleting folder '{folderPath}': {ex.Message}";
                return OperationResult.FailureResult(message);
            }
        }


        /// <summary>
        /// Deletes a file at the specified file path asynchronously.
        /// </summary>
        /// <param name="filePath">The full path of the file to delete.</param>
        /// <returns>True if the file was successfully deleted; otherwise, false.</returns>
        public async Task<OperationResult> DeleteFileAsync(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return OperationResult.FailureResult($"File path cannot be null or empty. {nameof(filePath)}");

            if (!File.Exists(filePath))
            {
                return OperationResult.FailureResult($"The file '{filePath}' does not exist.");
            }

            try
            {
                await Task.Run(() => File.Delete(filePath));
                return OperationResult.SuccessResult();
            }
            catch (UnauthorizedAccessException ex)
            {
                await displayAlertDialogService.DisplayAlertAsync("Access Denied", $"No access to delete file {filePath}:\n{ex.Message}", "OK");
                return OperationResult.FailureResult($"Access denied: {ex.Message}");
            }
            catch (IOException ex)
            {
                await displayAlertDialogService.DisplayAlertAsync("I/O Error", $"I/O error while deleting file {filePath}:\n{ex.Message}", "OK");
                return OperationResult.FailureResult($"I/O error: {ex.Message}");
            }
            catch (Exception ex)
            {
                await displayAlertDialogService.DisplayAlertAsync("Error", $"Error deleting file {filePath}:\n{ex.Message}", "OK");
                return OperationResult.FailureResult($"Unexpected error: {ex.Message}");
            }
        }

        public string GetFileName(string filePath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filePath))
                {
                    throw new ArgumentException("File path cannot be null, empty, or whitespace.");
                }

                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException("File not found at the specified path.", filePath);
                }

                return Path.GetFileNameWithoutExtension(filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return null;
            }
        }

        public string GetFolderPath(string filePath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filePath))
                {
                    throw new ArgumentException("File path cannot be null, empty, or whitespace.");
                }

                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException("File not found at the specified path.", filePath);
                }

                return Path.GetDirectoryName(filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return null;
            }
        }



        public bool IsFileInUse(string filePath)
        {
            if (File.Exists(filePath))
            {
                try
                {
                    using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                    {
                        fileStream.Close();
                    }
                }
                catch (FileNotFoundException)
                {
                    return false;
                }
                catch (IOException)
                {
                    return true;
                }
            }
            return false;
        }

        //public bool CheckFilesExistence(string folderPath)
        //{
        //    if (Directory.Exists(folderPath))
        //    {
        //        bool jsonExists = Directory.GetFiles(folderPath, "*.json").Any();
        //        bool pngExists = Directory.GetFiles(folderPath, $"*.{ImageFormatTypeConverter.ConvertImageFormatType(CoreConstants.ImageExtension)}").Any();

        //        return jsonExists && pngExists;
        //    }
        //    return false;
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="folderPath">Path to the folder containing json files</param>
        /// <param name="contentSelector"> the lamda expression that finds a keyword in a json file</param>
        /// <returns>The json file</returns>
        public string? GetJsonFilePath(string path, Func<JsonElement, bool> contentSelector)
        {
            try
            {
                if (File.Exists(path))
                {
                    var jsonString = File.ReadAllText(path);
                    using var jsonDoc = JsonDocument.Parse(jsonString);
                    var root = jsonDoc.RootElement;

                    if (contentSelector(root))
                    {
                        return path;
                    }
                    else
                    {
                        Debug.WriteLine($"JSON content did not match in file: {path}");
                        return null;
                    }
                }
                else if (Directory.Exists(path))
                {
                    var jsonFiles = Directory.GetFiles(path, "*.json");

                    foreach (var file in jsonFiles)
                    {
                        try
                        {
                            var jsonString = File.ReadAllText(file);
                            using var jsonDoc = JsonDocument.Parse(jsonString);
                            var root = jsonDoc.RootElement;

                            if (contentSelector(root))
                            {
                                return file;
                            }
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"Failed to parse JSON file {file}: {ex.Message}");
                        }
                    }

                    Debug.WriteLine("No matching JSON content found in directory: " + path);
                }
                else
                {
                    Debug.WriteLine("Path does not exist: " + path);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("An error occurred: " + ex.Message);
            }

            return null;
        }




        public string GetJsonFileName(string folderPath)
        {
            try
            {
                if (Directory.Exists(folderPath))
                {
                    var jsonFilePath = Directory.GetFiles(folderPath, "*.json").FirstOrDefault();
                    if (jsonFilePath != null)
                    {
                        return GetFileName(jsonFilePath);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
            return null;
        }

        public string GetImageFilePath(string folderPath)
        {
            if (Directory.Exists(folderPath))
            {
                return Directory.GetFiles(folderPath, $"*.{ImageFormatTypeConverter.ConvertImageFormatType(CoreConstants.ImageExtension)}").FirstOrDefault();
            }
            return null;
        }

        public static string DatabasePath(string folderPath, string dbFileName)
        {
            return Path.Combine(folderPath, dbFileName);
        }

        public OperationResult SaveCsvToDisk(string path, string content)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(path))
                return OperationResult.FailureResult("File path is empty.");

            if (string.IsNullOrWhiteSpace(content))
                return OperationResult.FailureResult("Content to write is empty.");

            try
            {
                var directory = Path.GetDirectoryName(path);
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                File.WriteAllText(path, content);
                return OperationResult.SuccessResult($"File saved successfully to: {path}");
            }
            catch (UnauthorizedAccessException ex)
            {
                return OperationResult.FailureResult($"Access denied when writing file: {ex.Message}");
            }
            catch (IOException ex)
            {
                return OperationResult.FailureResult($"IO error occurred while saving file: {ex.Message}");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"Unexpected error: {ex.Message}");
            }
        }

    }
}
