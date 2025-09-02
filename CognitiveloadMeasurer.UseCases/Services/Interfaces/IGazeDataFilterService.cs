using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models;

namespace CognitiveloadMeasurer.UseCases.Services.Interfaces
{
    public interface IGazeDataFilterService
    {
        Task<OperationResult> ApplyFilterPipelineAsync(string inputPath, string outputPath, GazeFilterOptions options);

    }


}
