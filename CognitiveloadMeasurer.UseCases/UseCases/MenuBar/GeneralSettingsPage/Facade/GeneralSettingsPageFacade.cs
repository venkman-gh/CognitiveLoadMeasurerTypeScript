using CognitiveloadMeasurer.UseCases.UseCases.MenuBar.GeneralSettingsPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveloadMeasurer.UseCases.UseCases.MenuBar.GeneralSettingsPage.Facade
{
    public class GeneralSettingsPageFacade: IGeneralSettingsPageFacade
    {
        private readonly ICopyLogToOutputFolderUseCase copyLogToOutputFolderUseCase;

        public GeneralSettingsPageFacade(ICopyLogToOutputFolderUseCase copyLogToOutputFolderUseCase)
        {
            this.copyLogToOutputFolderUseCase=copyLogToOutputFolderUseCase;
        }


        public async Task<OperationResult<string>> CopyLogToOutputFolderAsync(string outputPath)
        {
            return await copyLogToOutputFolderUseCase.ExecuteAsync(outputPath);
        }

    }
}
