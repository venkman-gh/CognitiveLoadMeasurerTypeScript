using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.UseCases.Converters;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage
{
    public class ExportShapeImageAsSvgToDiskUseCase : IExportShapeImageAsSvgToDiskUseCase
    {
        private readonly IDataTransferService dataTransferService;
        private readonly IFileDirectoryManager fileDirectoryManager;
       // private readonly ISetImagesFolderPathUseCase setImagesFolderPathUseCase;

        public ExportShapeImageAsSvgToDiskUseCase(
            IDataTransferService dataTransferService,
            IFileDirectoryManager fileDirectoryManager
       //     ISetImagesFolderPathUseCase setImagesFolderPathUseCase)
       )
        {
            this.dataTransferService = dataTransferService;
            this.fileDirectoryManager = fileDirectoryManager;
          //  this.setImagesFolderPathUseCase=setImagesFolderPathUseCase;
        }

        public async Task ExecuteAsync(byte[] data, string folderPath, string fileName)
        {
            var result = fileDirectoryManager.EnsureDirectoryCreated(folderPath);
            if (result.Success)
            {
                string fileNameWithExt = fileName + ".svg";
                var targetFilePath = Path.Combine(folderPath, fileNameWithExt);
                await FileDataConverter.WriteSvgByteArrayToFileAsync(targetFilePath, data);
            }

        }
    }

}
