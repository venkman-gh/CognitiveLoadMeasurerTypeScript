using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveloadMeasurer.UseCases.UseCases.MenuBar.GeneralSettingsPage.Interfaces
{
    public interface ICopyLogToOutputFolderUseCase
    {
        Task<OperationResult<string>> ExecuteAsync(string outputFolderPath);
    }
}