using CognitiveLoadMeasurer.Domain.Models;
using CognitiveloadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs.Charts;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsChartsPage.Interfaces
{
    public interface IGetDataForDurationHistogramUseCase
    {
        OperationResult<List<HistogramChartInputDto>> Execute(List<ParticipantTaskFlatExportDto> exports, double binSize = 2.0, int maxBins = 10);
    }
}