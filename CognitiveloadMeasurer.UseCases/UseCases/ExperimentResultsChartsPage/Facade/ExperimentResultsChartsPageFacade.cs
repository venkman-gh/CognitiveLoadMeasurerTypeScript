using CognitiveloadMeasurer.UseCases.Models.Dtos;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsChartsPage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsHomePage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs.Charts;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsChartsPage.Facade
{
    public class ExperimentResultsChartsPageFacade: IExperimentResultsChartsPageFacade
    {
        private readonly IGetExperimentUseCase getExperimentUseCase;
        private readonly IGetDataForComplexityVsDurationChartForExperimentUseCase getDataForComplexityVsDurationChartForExperimentUseCase;
        private readonly IGetResultsDataForExperimentUseCase getResultsDataForExperimentUseCase;
        private readonly ISaveResultsToDiskUseCase saveResultsToDiskUseCase;
        private readonly IGetDataForDurationHistogramUseCase getDataForDurationHistogramUseCase;

        public ExperimentResultsChartsPageFacade(
            IGetExperimentUseCase getExperimentUseCase,
            IGetDataForComplexityVsDurationChartForExperimentUseCase getDataForComplexityVsDurationChartForExperimentUseCase,
            IGetResultsDataForExperimentUseCase getResultsDataForExperimentUseCase,
            ISaveResultsToDiskUseCase saveResultsToDiskUseCase,
            IGetDataForDurationHistogramUseCase getDataForDurationHistogramUseCase

            )
        {
            this.getExperimentUseCase=getExperimentUseCase;
            this.getDataForComplexityVsDurationChartForExperimentUseCase=getDataForComplexityVsDurationChartForExperimentUseCase;
            this.getResultsDataForExperimentUseCase=getResultsDataForExperimentUseCase;
            this.saveResultsToDiskUseCase=saveResultsToDiskUseCase;
            this.getDataForDurationHistogramUseCase=getDataForDurationHistogramUseCase;
        }

        public async Task<OperationResult<ExperimentDto>> GetExperimentDtoAsync(Guid expId)
        {
            return await getExperimentUseCase.ExecuteAsync(expId);
        }


        public async Task<OperationResult<ScatterChartData>> GetDataForComplexityVsDurationChartForExperimentAsync(List<ParticipantTaskFlatExportDto> results)
        {
            return await getDataForComplexityVsDurationChartForExperimentUseCase.ExecuteAsync(results);
        }

        public string GetOutputFolder(string folderTitle)
        {
            return saveResultsToDiskUseCase.GetOutputFolder(folderTitle);
        }

        public async Task<OperationResult<List<ParticipantTaskFlatExportDto>>> GetResultsForExperiment(Guid expId)
        {
            return await getResultsDataForExperimentUseCase.ExecuteAsync(expId);
        }

        public OperationResult<List<HistogramChartInputDto>> GetDataForDurationHistogram(List<ParticipantTaskFlatExportDto> exports, double binSize, int maxBins)
        {
            return getDataForDurationHistogramUseCase.Execute(exports, binSize, maxBins);
        }
    }
}
