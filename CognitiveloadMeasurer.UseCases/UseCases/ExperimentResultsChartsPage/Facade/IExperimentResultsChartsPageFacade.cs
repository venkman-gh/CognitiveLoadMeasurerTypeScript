using CognitiveloadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs.Charts;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsChartsPage.Facade
{
    public interface IExperimentResultsChartsPageFacade
    {
        Task<OperationResult<ExperimentDto>> GetExperimentDtoAsync(Guid expId);
        Task<OperationResult<ScatterChartData>> GetDataForComplexityVsDurationChartForExperimentAsync(List<ParticipantTaskFlatExportDto> results);
        OperationResult<List<HistogramChartInputDto>> GetDataForDurationHistogram(List<ParticipantTaskFlatExportDto> exports, double binSize = 2.0, int maxBins = 10);
        Task<OperationResult<List<ParticipantTaskFlatExportDto>>> GetResultsForExperiment(Guid expId);
        string GetOutputFolder(string folderTitle);

    }
}