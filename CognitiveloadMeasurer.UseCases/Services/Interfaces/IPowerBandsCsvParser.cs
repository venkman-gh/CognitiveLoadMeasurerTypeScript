using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;

namespace CognitiveLoadMeasurer.UseCases.Services.Interfaces
{
    public interface IPowerBandsCsvParser
    {
        Task<OperationResult<List<PowerBandsSample>>> ParseAsync(string csvFilePath, TimestampFormat timestampFormat);
    }
}