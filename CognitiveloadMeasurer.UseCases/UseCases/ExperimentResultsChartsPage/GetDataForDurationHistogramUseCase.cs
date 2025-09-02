using CognitiveloadMeasurer.UseCases.Mappers;
using CognitiveloadMeasurer.UseCases.Models.Dtos;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsChartsPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Visualizations.Helpers;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs.Charts;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsChartsPage
{
    public class GetDataForDurationHistogramUseCase: IGetDataForDurationHistogramUseCase
    {

        public OperationResult<List<HistogramChartInputDto>> Execute(List<ParticipantTaskFlatExportDto> exports, double binSize = 2.0, int maxBins = 10 )
        {
            if (!exports.Any())
                return OperationResult<List<HistogramChartInputDto>>.FailureResult("No data provided");

            double maxDuration = exports.Max(e => e.Duration.TotalSeconds);
            var bins = HistogramBinHelper.GenerateBins(maxDuration, binSize, maxBins);

            var domainHistograms = exports.ToHistogramDataPerTaskWithBins(bins);
            var combinedHistogram = exports.ToCombinedHistogramWithBins(bins);
            domainHistograms.Add(combinedHistogram); 

            var histogramDtos = domainHistograms.ToDtos();

            return OperationResult<List<HistogramChartInputDto>>.SuccessResult(histogramDtos);
        }
    }
}
