using CognitiveLoadMeasurer.Presentation.Models;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;

namespace CognitiveLoadMeasurer.Presentation.Platforms.Windows
{
    public class FilePickerService : IFilePickerService
    {
        public async Task<IEnumerable<FilePickerResultDto>> PickMultipleFilesAsync(string pickerTitle, IDictionary<DevicePlatform, IEnumerable<string>> allowedFileTypes)
        {
            var customFileType = new FilePickerFileType(allowedFileTypes);

            var files = await FilePicker.PickMultipleAsync(new PickOptions
            {
                PickerTitle = pickerTitle,
                FileTypes = customFileType
            });

            if (files == null)
            {
                return Enumerable.Empty<FilePickerResultDto>();
            }

            return files.Select(f => new FilePickerResultDto
            {
                FullPath = f.FullPath,
                FileName = f.FileName
            });
        }

        public async Task<FilePickerResultDto> PickSingleFileAsync(string pickerTitle, IDictionary<DevicePlatform, IEnumerable<string>> allowedFileTypes)
        {
            var customFileType = new FilePickerFileType(allowedFileTypes);

            var file = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = pickerTitle,
                FileTypes = customFileType
            });

            return file == null ? null : new FilePickerResultDto
            {
                FullPath = file.FullPath,
                FileName = file.FileName
            };
        }
    }
}
