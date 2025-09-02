namespace CognitiveLoadMeasurer.Domain.Visualizations.Models
{
    public class EyeMovementVisualizationData : IVisualizationData
    {
        public string Timestamp { get; set; }
        public string EndTimestamp { get; set; }
        public string Duration { get; set; }
        public double X { get; set; } 
        public double Y { get; set; }
        public string MovementType { get; set; } // e.g., "Fixation", "Saccade"
        public int SequenceNumber { get; set; }

        // Since the Timestamp, EndTimestamp and Duration are stored as a string in the json based on UXI, we need to convert this back
        public TimeSpan DurationTimeSpan => TimeSpan.TryParse(Duration, out var result) ? result : TimeSpan.Zero;
        public long TimestampMs => long.TryParse(Timestamp, out var result) ? result : 0L;
        public long EndTimestampMs => long.TryParse(EndTimestamp, out var result) ? result : 0L;

    }

}