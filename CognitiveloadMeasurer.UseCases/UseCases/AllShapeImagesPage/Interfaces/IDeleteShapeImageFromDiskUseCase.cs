using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage.Interfaces
{
    public interface IDeleteShapeImageFromDiskUseCase
    {
        Task<OperationResult> ExecuteAsync(string pathToFile);
    }
}