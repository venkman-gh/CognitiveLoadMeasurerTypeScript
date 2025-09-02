using CognitiveloadMeasurer.UseCases.Models.Dtos;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsChartsPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;
using CognitiveLoadMeasurer.UseCases.Mappers;
using CognitiveLoadMeasurer.UseCases.Visualizations.Factories.Charts;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsChartsPage
{
    public class GetDataForComplexityVsDurationChartForExperimentUseCase: IGetDataForComplexityVsDurationChartForExperimentUseCase
    {
        private readonly IComplexityVsDurationChartFactory chartFactory;

        public GetDataForComplexityVsDurationChartForExperimentUseCase(
            IComplexityVsDurationChartFactory chartFactory)
        {
            this.chartFactory = chartFactory;
        }

        public async Task<OperationResult<ScatterChartData>> ExecuteAsync(List<ParticipantTaskFlatExportDto> results)
        {
            var chartInput = results.ToChartInputDtos();
            var chart = chartFactory.Create(chartInput);

            return OperationResult<ScatterChartData>.SuccessResult(chart);
        }
    }

}
