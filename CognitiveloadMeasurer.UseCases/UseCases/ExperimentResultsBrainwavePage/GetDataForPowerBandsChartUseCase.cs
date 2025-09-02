using CognitiveloadMeasurer.UseCases.Helpers;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsBrainwavePage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;
using CognitiveLoadMeasurer.UseCases.Mappers;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsBrainwavePage
{
    public class GetDataForPowerBandsChartUseCase: IGetDataForPowerBandsChartUseCase
    {
        private readonly IPowerBandsCsvParser powerBandsCsvParser;

        public GetDataForPowerBandsChartUseCase(IPowerBandsCsvParser powerBandsCsvParser)
        {
            this.powerBandsCsvParser=powerBandsCsvParser;
        }

        public async Task<OperationResult<LineChartData>> ExecuteAsync(string csvFilePath, TimestampFormat timestampFormat)
        {
            var type = EmotivFilePathHelper.ParseStreamTypeFromFilePath(csvFilePath);
            if (type == EmotivStreamType.PowerBands)
            {
                var parseResult = await powerBandsCsvParser.ParseAsync(csvFilePath, timestampFormat);
                if (!parseResult.Success)
                    return OperationResult<LineChartData>.FailureResult(parseResult.Message);

                var chartData = parseResult.Data.ToLineChartData();
                return OperationResult<LineChartData>.SuccessResult(chartData);
            }
            return OperationResult<LineChartData>.FailureResult($"Csv file is not of type Powerbands: {type}");
        }
    }
}
