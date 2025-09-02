using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Services.Interfaces
{
    public interface IScreenshotHelper
    {
        OperationResult TakeAndSave(string path, ImageFormatType formatType);
    }
}