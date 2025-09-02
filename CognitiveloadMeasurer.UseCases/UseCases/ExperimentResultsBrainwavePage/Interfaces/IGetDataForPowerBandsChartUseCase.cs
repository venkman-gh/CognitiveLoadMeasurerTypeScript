using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsBrainwavePage.Interfaces
{
    public interface IGetDataForPowerBandsChartUseCase
    {
        Task<OperationResult<LineChartData>> ExecuteAsync(string csvFilePath, TimestampFormat timestampFormat);
    }
}