using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsBrainwavePage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsBrainwavePage.Facade
{
    public class ExperimentResultsBrainwavePageFacade: IExperimentResultsBrainwavePageFacade
    {
        private readonly IGetDataForPowerBandsChartUseCase getDataForPowerBandsChartUseCase;
        private readonly IGetExperimentUseCase getExperimentUseCase;
        private readonly IGetParticipantTaskRecordedDataCollectionUseCase getParticipantTaskRecordedDataCollectionUseCase;

        public ExperimentResultsBrainwavePageFacade(
            IGetDataForPowerBandsChartUseCase getDataForPowerBandsChartUseCase,
            IGetExperimentUseCase getExperimentUseCase,
            IGetParticipantTaskRecordedDataCollectionUseCase getParticipantTaskRecordedDataCollectionUseCase
            )
        {
            this.getDataForPowerBandsChartUseCase=getDataForPowerBandsChartUseCase;
            this.getExperimentUseCase=getExperimentUseCase;
            this.getParticipantTaskRecordedDataCollectionUseCase=getParticipantTaskRecordedDataCollectionUseCase;
        }

        public async Task<OperationResult<ExperimentDto>> GetExperimentDtoAsync(Guid expId)
        {
            return await getExperimentUseCase.ExecuteAsync(expId);
        }


        public async Task<OperationResult<LineChartData>> GetDataForPowerBandsChartAsync(string pathToPowCsv, TimestampFormat timestampFormat)
        {
            return await getDataForPowerBandsChartUseCase.ExecuteAsync(pathToPowCsv, timestampFormat);
        }

        public async Task<OperationResult<List<ParticipantTaskRecordedDataDto>>> GetParticipantTaskRecordedDatasetAsync(Guid expId)
        {
            return await getParticipantTaskRecordedDataCollectionUseCase.ExecuteAsync(expId);
        }
    }
}
