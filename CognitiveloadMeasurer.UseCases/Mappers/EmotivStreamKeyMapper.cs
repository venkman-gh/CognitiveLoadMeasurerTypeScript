using CognitiveLoadMeasurer.Domain.Models.Emotiv;

namespace CognitiveloadMeasurer.UseCases.Mappers
{
    public static class EmotivStreamKeyMapper
    {
        public static EmotivStreamType ToEnum(string key) =>
            key.ToLowerInvariant() switch
            {
                "pow" => EmotivStreamType.PowerBands,
                "eeg" => EmotivStreamType.RawEEG,
                "mot" => EmotivStreamType.Motion,
                "met" => EmotivStreamType.PerformanceMetrics,
                _ => EmotivStreamType.Unknown
            };

        public static string ToKey(EmotivStreamType type) =>
            type switch
            {
                EmotivStreamType.PowerBands => "pow",
                EmotivStreamType.RawEEG => "eeg",
                EmotivStreamType.Motion => "mot",
                EmotivStreamType.PerformanceMetrics => "met",
                _ => string.Empty
            };
    }

}
