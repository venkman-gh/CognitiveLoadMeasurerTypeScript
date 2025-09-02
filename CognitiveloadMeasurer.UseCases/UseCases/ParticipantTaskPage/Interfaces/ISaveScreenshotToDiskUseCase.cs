using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveloadMeasurer.UseCases.UseCases.ParticipantTaskPage.Interfaces
{
    public interface ISaveScreenshotToDiskUseCase
    {
        OperationResult Execute(string filePath, ImageFormatType imageFormatType);
    }
}