// Namespace: CognitiveLoadMeasurer.UseCases.Visualizations.Services

using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models;

namespace CognitiveLoadMeasurer.UseCases.Services
{
    public interface IVisualizationCoordinator
    {
        Task<OperationResult> CreateVisualizationAsync(
         string inputFolder,
         string imagePath,
         string outputFolder,
         Visualization visualization);

        Task<OperationResult> CreateAggregatedVisualizationAsync(List<string> gazeDataPaths, string screenshotPath, string outputFolder, Visualization visualization);
    }
}