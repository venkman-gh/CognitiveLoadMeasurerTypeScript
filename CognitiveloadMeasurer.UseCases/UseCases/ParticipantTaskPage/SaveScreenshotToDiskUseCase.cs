using CognitiveloadMeasurer.UseCases.UseCases.ParticipantTaskPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.ParticipantTaskPage
{
    public class SaveScreenshotToDiskUseCase: ISaveScreenshotToDiskUseCase
    {
        private readonly IFileDirectoryManager fileDirectoryManager;
        private readonly IScreenshotHelper screenshotHelper;

        public SaveScreenshotToDiskUseCase(IFileDirectoryManager fileDirectoryManager, IScreenshotHelper screenshotHelper)
        {
            this.fileDirectoryManager=fileDirectoryManager;
            this.screenshotHelper=screenshotHelper;
        }


        public OperationResult Execute(string filePath, ImageFormatType imageFormatType)
        {
            try
            {
                string directoryPath = Path.GetDirectoryName(filePath);
                var result = fileDirectoryManager.EnsureDirectoryCreated(directoryPath);
                if (!result.Success)
                    return OperationResult.FailureResult(result.Message);

                return screenshotHelper.TakeAndSave(filePath, imageFormatType);


            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"Failed to save screenshot: {ex.Message}");
            }
        }

    }
  }
