using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CognitiveloadMeasurer.UseCases.Helpers
{
    public class EmotivTimestampFormatter
    {
        private DateTimeOffset? _firstTimestamp;
        private DateTimeOffset _recordingStart;

        public void StartRecording()
        {
            _firstTimestamp = null;
            _recordingStart = DateTimeOffset.UtcNow;
        }

        public string Format(DateTime timestamp, TimestampFormat format)
        {
            var tsOffset = new DateTimeOffset(DateTime.SpecifyKind(timestamp, DateTimeKind.Utc));

            // Set reference point on first call
            if (_firstTimestamp == null)
                _firstTimestamp = tsOffset;

            return format switch
            {
                TimestampFormat.Iso8601 =>
                    tsOffset.ToString("O", CultureInfo.InvariantCulture),

                TimestampFormat.UnixSeconds =>
                    tsOffset.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture),

                TimestampFormat.UnixMilliseconds =>
                    tsOffset.ToUnixTimeMilliseconds().ToString(CultureInfo.InvariantCulture),

                TimestampFormat.ElapsedSeconds =>
                    (tsOffset - _firstTimestamp.Value).TotalSeconds.ToString("F3", CultureInfo.InvariantCulture),

                TimestampFormat.ElapsedMilliseconds =>
                    (tsOffset - _firstTimestamp.Value).TotalMilliseconds.ToString("F0", CultureInfo.InvariantCulture),

                _ => tsOffset.ToString("O", CultureInfo.InvariantCulture)
            };
        }
    }
}
