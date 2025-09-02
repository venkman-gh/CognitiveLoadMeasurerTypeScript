using CognitiveloadMeasurer.UseCases.Mappers;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;

namespace CognitiveloadMeasurer.UseCases.Helpers
{
    public static class EmotivFilePathHelper
    {
        /// <summary>
        /// Gets the path to the CSV holding Emotiv stream data by key (legacy).
        /// </summary>
        public static string GetFilePath(string folderPath, string baseFileName, string streamKey)
        {
            return Path.Combine(folderPath, $"{baseFileName}_{streamKey}.csv");
        }

        /// <summary>
        /// Gets the path to the CSV using strongly typed stream.
        /// </summary>
        public static string GetFilePath(string folderPath, string baseFileName, EmotivStreamType streamType)
        {
            var key = EmotivStreamKeyMapper.ToKey(streamType);
            return GetFilePath(folderPath, baseFileName, key);
        }

        /// <summary>
        /// Converts a string holding comma-separated string of keys to a collection.
        /// </summary>
        public static IEnumerable<string> ParseStreams(string streamsRecorded)
        {
            return streamsRecorded?
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                ?? Enumerable.Empty<string>();
        }

        /// <summary>
        /// Converts a list of EmotivStreamOptions to a comma-separated string of keys.
        /// </summary>
        public static string GetStreamKeysAsCommaSeparatedString(IEnumerable<EmotivStreamOption> selectedStreams)
        {
            if (selectedStreams == null)
                return string.Empty;

            return string.Join(",", selectedStreams
                .Select(s => s.Key?.Trim())
                .Where(k => !string.IsNullOrWhiteSpace(k)));
        }

        /// <summary>
        /// Parses a file path like "recording_pow.csv" into EmotivStreamType.
        /// </summary>
        public static EmotivStreamType ParseStreamTypeFromFilePath(string filePath)
        {
            var fileName = Path.GetFileNameWithoutExtension(filePath); // e.g. "recording_pow"
            var parts = fileName.Split('_');
            if (parts.Length < 2)
                return EmotivStreamType.Unknown;

            var streamKey = parts[^1]; // get last part after "_"
            return EmotivStreamKeyMapper.ToEnum(streamKey);
        }
    }
}
