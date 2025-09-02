using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveloadMeasurer.UseCases.UseCases.MenuBar.GeneralSettingsPage.Facade
{
    public interface IGeneralSettingsPageFacade
    {
        Task<OperationResult<string>> CopyLogToOutputFolderAsync(string outputPath);
    }
}