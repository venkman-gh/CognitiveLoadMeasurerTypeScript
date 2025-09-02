using CognitiveloadMeasurer.UseCases.Models.Dtos;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsHomePage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsHomePage.Facade
{
    public class ExperimentResultsHomePageFacade : IExperimentResultsHomePageFacade
    {
        private readonly IGetExperimentUseCase getExperimentUseCase;
        private readonly IGetResultsDataForExperimentUseCase getResultsDataForExperimentUseCase;
        private readonly ISaveResultsToDiskUseCase saveResultsToDiskUseCase;

        public ExperimentResultsHomePageFacade(
            IGetExperimentUseCase getExperimentUseCase,
            IGetResultsDataForExperimentUseCase getResultsDataForExperimentUseCase,
            ISaveResultsToDiskUseCase saveResultsToDiskUseCase)
        {
            this.getExperimentUseCase=getExperimentUseCase;
            this.getResultsDataForExperimentUseCase=getResultsDataForExperimentUseCase;
            this.saveResultsToDiskUseCase=saveResultsToDiskUseCase;
        }

        public async Task<OperationResult<ExperimentDto>> GetExperimentDtoAsync(Guid expId)
        {
            return await getExperimentUseCase.ExecuteAsync(expId);
        }

        public async Task<OperationResult<List<ParticipantTaskFlatExportDto>>> GetResultsForExperiment(Guid expId)
        {
            return await getResultsDataForExperimentUseCase.ExecuteAsync(expId);
        }

        //public async Task<OperationResult<ScatterChartData>> GetComplexityVsDurationChartForExperimentAsync(List<ParticipantTaskFlatExportDto> results)
        //{
        //    return await getComplexityVsDurationChartForExperimentUseCase.ExecuteAsync(results);
        //}

        public async Task<OperationResult> ExportResultsToCsvAsync(List<ParticipantTaskFlatExportDto> items, string expTitle)
        {
            return await saveResultsToDiskUseCase.ExportResultsToCsvAsync(items, expTitle);
        }
        public string GetOutputFolder(string folderTitle)
        {
            return saveResultsToDiskUseCase.GetOutputFolder(folderTitle);
        }

    }
}