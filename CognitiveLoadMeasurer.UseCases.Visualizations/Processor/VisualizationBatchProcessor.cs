using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Progress;
using CognitiveLoadMeasurer.UseCases.Services;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Processor
{
    public class VisualizationBatchProcessor : IVisualizationBatchProcessor
    {
        private readonly IVisualizationCoordinator _visualizationCoordinator;

        public event Action<VisualizationProgressReport> ProgressUpdated;

        public VisualizationBatchProcessor(IVisualizationCoordinator visualizationCoordinator)
        {
            _visualizationCoordinator = visualizationCoordinator;
        }

        public async Task<List<OperationResult>> ExecuteAsync(List<VisualizationJob> jobs)
        {
            var results = new List<OperationResult>();
            int total = jobs.Count;
            int current = 0;

            foreach (var job in jobs)
            {
                current++;
                try
                {
                    var context = job.Context;

                    if (context is GazeVisualizationContext gazeContext)
                    {
                        string inputPath = gazeContext.Visualization.VisualizationType == VisualizationType.Scanpath
                            ? gazeContext.InputDataPathScanpath
                            : gazeContext.InputDataPathGaze;

                        var result = await _visualizationCoordinator.CreateVisualizationAsync(
                            inputPath,
                            gazeContext.ScreenshotPath,
                            job.OutputFolder,
                            gazeContext.Visualization
                        );

                        results.Add(result);

                        ProgressUpdated?.Invoke(new VisualizationProgressReport
                        {
                            Current = current,
                            Total = total,
                            TaskName = job.FileName,
                            VisualizationType = context.Visualization.VisualizationType.ToString(),
                            Status = result.Success ? "Completed" : "Error",
                            Message = result.Message
                        });
                    }
                    else if (context is AggregatedGazeVisualizationContext aggContext)
                    {
                        var result = await _visualizationCoordinator.CreateAggregatedVisualizationAsync(
                            aggContext.InputDataPathsGaze,
                            aggContext.ScreenshotPath,
                            job.OutputFolder,
                            aggContext.Visualization
                        );

                        results.Add(result);

                        ProgressUpdated?.Invoke(new VisualizationProgressReport
                        {
                            Current = current,
                            Total = total,
                            TaskName = job.FileName,
                            VisualizationType = context.Visualization.VisualizationType.ToString(),
                            Status = result.Success ? "Completed" : "Error",
                            Message = result.Message
                        });
                    }
                }
                catch (Exception ex)
                {
                    results.Add(OperationResult.FailureResult(ex.Message));

                    ProgressUpdated?.Invoke(new VisualizationProgressReport
                    {
                        Current = current,
                        Total = total,
                        TaskName = job.FileName,
                        VisualizationType = job.Context.Visualization.VisualizationType.ToString(),
                        Status = "Error",
                        Message = ex.Message
                    });
                }
            }

            return results;
        }

    }

}
