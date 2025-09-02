using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces
{
    public interface ICalculateFixationsUseCase
    {
        Task<OperationResult> ExecuteAsync(string folderPath);
        Task<OperationResult> ExecuteAsync(Guid participantTaskId, string inputFile, string outputFile);
    }
}