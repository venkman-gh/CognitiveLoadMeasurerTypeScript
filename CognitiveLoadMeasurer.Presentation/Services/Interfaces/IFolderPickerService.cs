namespace CognitiveLoadMeasurer.Presentation.Services.Interfaces
{ 
    public interface IFolderPickerService
    {
        /// <summary>
        /// Opens a folder picker and returns the selected folder’s path.
        /// </summary>
        /// <returns>The full path of the selected folder, or null if none was selected.</returns>
        Task<string> PickFolderAsync();
    }

}
