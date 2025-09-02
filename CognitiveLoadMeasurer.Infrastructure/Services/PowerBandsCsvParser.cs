
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using System.Globalization;

namespace CognitiveLoadMeasurer.Infrastructure.Services;


public class PowerBandsCsvParser : IPowerBandsCsvParser
{
    private readonly IAppLogger appLogger;

    public PowerBandsCsvParser(IAppLogger appLogger)
    {
        this.appLogger=appLogger;
    }
    public async Task<OperationResult<List<PowerBandsSample>>> ParseAsync(string csvFilePath, TimestampFormat timestampFormat)
    {
        try
        {
            if (!File.Exists(csvFilePath))
            {
                appLogger.LogError($"CSV file not found at {csvFilePath}");
                return OperationResult<List<PowerBandsSample>>.FailureResult("CSV file not found.");
            }
            var lines = await File.ReadAllLinesAsync(csvFilePath);
            if (lines.Length < 2)
            {
                appLogger.LogError("CSV is empty or missing headers.");
                return OperationResult<List<PowerBandsSample>>.FailureResult("CSV is empty or missing headers.");
            }
            var headers = lines[0].Split(',').Select(h => h.Trim()).ToList();
            int timestampIndex = headers.FindIndex(h => h.Equals("Timestamp", StringComparison.OrdinalIgnoreCase));

            if (timestampIndex == -1)
            {
                appLogger.LogError("CSV is missing a 'Timestamp' column.");
                return OperationResult<List<PowerBandsSample>>.FailureResult("CSV is missing a 'Timestamp' column.");
            }
            var samples = new List<PowerBandsSample>();

            foreach (var line in lines.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var values = line.Split(',');

                if (values.Length != headers.Count) continue;
                if (!TryParseTimestamp(values[timestampIndex], timestampFormat, out var timestamp))
                    continue;

                var sample = new PowerBandsSample { Timestamp = timestamp };

                for (int i = 0; i < headers.Count; i++)
                {
                    if (i == timestampIndex) continue;

                    var key = headers[i];
                    if (double.TryParse(values[i], NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                    {
                        sample.Bands[key] = value;
                    }
                }

                samples.Add(sample);
            }
            appLogger.LogInfo($"Successfully created {samples.Count()} PowerBandsSamples.");
            return OperationResult<List<PowerBandsSample>>.SuccessResult(samples);
        }
        catch (Exception ex)
        {
            appLogger.LogFatal($"Failed to parse CSV: {ex.Message}");
            return OperationResult<List<PowerBandsSample>>.FailureResult($"Failed to parse CSV: {ex.Message}");
        }
    }
    private bool TryParseTimestamp(string value, TimestampFormat format, out double timestamp)
    {
        switch (format)
        {
            case TimestampFormat.Iso8601:
                if (DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var dt))
                {
                    timestamp = dt.ToUnixTimeSeconds();
                    return true;
                }
                break;

            case TimestampFormat.UnixMilliseconds:
                if (long.TryParse(value, out var ms))
                {
                    timestamp = ms / 1000.0; // Normalize to seconds
                    return true;
                }
                break;

            case TimestampFormat.UnixSeconds:
                if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var seconds))
                {
                    timestamp = seconds;
                    return true;
                }
                break;
        }

        timestamp = default;
        return false;
    }


}

