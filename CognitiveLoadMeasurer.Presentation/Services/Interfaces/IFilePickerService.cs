using CognitiveLoadMeasurer.Presentation.Models;

namespace CognitiveLoadMeasurer.Presentation.Services.Interfaces
{
    public interface IFilePickerService
    {
        Task<IEnumerable<FilePickerResultDto>> PickMultipleFilesAsync(string pickerTitle, IDictionary<DevicePlatform, IEnumerable<string>> allowedFileTypes);
        Task<FilePickerResultDto> PickSingleFileAsync(string pickerTitle, IDictionary<DevicePlatform, IEnumerable<string>> allowedFileTypes);
    }
}
