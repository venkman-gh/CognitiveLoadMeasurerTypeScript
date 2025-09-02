using CognitiveloadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsHomePage.Facade
{
    public interface IExperimentResultsHomePageFacade
    {
        Task<OperationResult<ExperimentDto>> GetExperimentDtoAsync(Guid expId);
        Task<OperationResult<List<ParticipantTaskFlatExportDto>>> GetResultsForExperiment(Guid expId);
        //Task<OperationResult<ScatterChartData>> GetComplexityVsDurationChartForExperimentAsync(List<ParticipantTaskFlatExportDto> results);
        Task<OperationResult> ExportResultsToCsvAsync(List<ParticipantTaskFlatExportDto> items, string expTitle);
        string GetOutputFolder(string folderTitle);

    }
}