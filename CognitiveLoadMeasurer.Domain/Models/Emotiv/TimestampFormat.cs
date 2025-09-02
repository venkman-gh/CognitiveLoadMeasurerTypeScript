namespace CognitiveLoadMeasurer.Domain.Models.Emotiv
{
    public enum TimestampFormat
    {
        Iso8601,
        UnixSeconds,
        UnixMilliseconds,

        /// <summary>
        /// Seconds since the first Emotiv sample was received.
        /// </summary>
        ElapsedSeconds,

        /// <summary>
        /// Milliseconds since the first Emotiv sample was received.
        /// </summary>
        ElapsedMilliseconds
    }

}
