using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models;

namespace CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Services.Interfaces
{
    public interface IGazeDataProvider
    {
        Task<OperationResult<IEnumerable<GazeVisualizationData>>> GetGazeDataAsync(double screenWidth, double screenHeight);
        Task<OperationResult<IEnumerable<GazeVisualizationData>>> GetCombinedGazeDataAsync(double screenWidth, double screenHeight);
    }

}
