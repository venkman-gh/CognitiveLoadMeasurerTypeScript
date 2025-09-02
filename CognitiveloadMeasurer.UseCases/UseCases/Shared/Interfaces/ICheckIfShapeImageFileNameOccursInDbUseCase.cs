using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces
{
    public interface ICheckIfShapeImageFileNameOccursInDbUseCase
    {
        Task<OperationResult> ExecuteAsync(string fileName);
    }
}