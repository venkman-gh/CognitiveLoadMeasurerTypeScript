using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsBrainwavePage.Facade
{
    public interface IExperimentResultsBrainwavePageFacade
    {
        Task<OperationResult<ExperimentDto>> GetExperimentDtoAsync(Guid expId);
        Task<OperationResult<LineChartData>> GetDataForPowerBandsChartAsync(string pathToPowCsv, TimestampFormat timestampFormat);
        Task<OperationResult<List<ParticipantTaskRecordedDataDto>>> GetParticipantTaskRecordedDatasetAsync(Guid expId);
    }
}