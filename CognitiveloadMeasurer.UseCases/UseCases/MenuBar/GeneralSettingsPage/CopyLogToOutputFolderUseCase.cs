using CognitiveloadMeasurer.UseCases.Services.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.MenuBar.GeneralSettingsPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveloadMeasurer.UseCases.UseCases.MenuBar.GeneralSettingsPage
{
    public class CopyLogToOutputFolderUseCase: ICopyLogToOutputFolderUseCase
    {
        private readonly IAppLoggerFileManager appLoggerFileManager;

        public CopyLogToOutputFolderUseCase(IAppLoggerFileManager appLoggerFileManager)
        {
            this.appLoggerFileManager=appLoggerFileManager;
        }

        public async Task<OperationResult<string>> ExecuteAsync(string outputFolderPath)
        {
            return await appLoggerFileManager.CreateLogArchiveAsync(outputFolderPath);
        }
    }
}
