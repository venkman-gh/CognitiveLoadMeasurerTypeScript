using CognitiveLoadMeasurer.Domain.Models;
using Tobii.Research;

namespace CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Services.Interfaces
{
    public interface IGazeDataService
    {
        Task<List<GazeDataEventArgs>> LoadGazeDataFromJsonAsync(string filePath);
        Task<OperationResult> SaveGazeDataToFileAsync(List<GazeDataEventArgs> gazeData, string filePath);
    }
}