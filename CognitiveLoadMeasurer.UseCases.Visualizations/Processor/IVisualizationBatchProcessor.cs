using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Progress;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Processor
{
    public interface IVisualizationBatchProcessor
    {
        event Action<VisualizationProgressReport> ProgressUpdated;
        Task<List<OperationResult>> ExecuteAsync(List<VisualizationJob> jobs);
    }

}
