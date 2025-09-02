using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage
{
    public class DeleteShapeImageFromDiskUseCase: IDeleteShapeImageFromDiskUseCase
    {
        private readonly IFileDirectoryManager fileDirectoryManager;

        public DeleteShapeImageFromDiskUseCase(IFileDirectoryManager fileDirectoryManager)
        {
            this.fileDirectoryManager=fileDirectoryManager;
        }

        public async Task<OperationResult> ExecuteAsync(string pathToFile)
        {
            return await fileDirectoryManager.DeleteFileAsync(pathToFile);
        }

    }
}
