using CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.Shared
{
    public class CheckIfFileExistsOnDiskUseCase: ICheckIfFileExistsOnDiskUseCase
    {
        private readonly IFileDirectoryManager fileDirectoryManager;

        public CheckIfFileExistsOnDiskUseCase(IFileDirectoryManager fileDirectoryManager)
        {
            this.fileDirectoryManager=fileDirectoryManager;
        }
        public bool Execute(string path)
        {
            return fileDirectoryManager.FilePathExists(path);
        }
    }
}
