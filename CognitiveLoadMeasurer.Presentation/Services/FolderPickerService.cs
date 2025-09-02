using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CommunityToolkit.Maui.Storage;

namespace CognitiveLoadMeasurer.Presentation.Services
{
    public class FolderPickerService : IFolderPickerService
    {

        public async Task<string> PickFolderAsync()
        {
            var result = await FolderPicker.Default.PickAsync();
            if (result.IsSuccessful)
            {
                return result.Folder.Path;
            }
            else
            {
                // Handle error or return a default folder path.
                return string.Empty;
            }
        }


    }
}