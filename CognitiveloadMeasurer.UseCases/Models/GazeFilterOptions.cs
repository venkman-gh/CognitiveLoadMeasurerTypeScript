public class GazeFilterOptions
{
    public string TimestampField { get; set; } = "Timestamp";
    public string TimestampFormat { get; set; } = "ticks:us";


    // --- Timestamp Filtering ---
    public DateTimeOffset? TimestampFrom { get; set; } = null; // optional: filter starting time
    public DateTimeOffset? TimestampTo { get; set; } = null;   // optional: filter ending time


    // --- Fill In Gaps ---
    public bool FillInGaps { get; set; } = true;
    public int? MaxGapDurationMs { get; set; } = 75;

    // --- Eye Selection ---
    public string EyeSelection { get; set; } = "Average";
    // Options: "Left", "Right", "Average", "StrictAverage"

    // --- Denoising ---
    public bool Denoise { get; set; } = true;
    public string DenoiseAlgorithm { get; set; } = "exponential";// Options: "exponential", "moving", Default to exponential smoothing
    public double? DenoiseAlpha { get; set; } = 0.3; // Default alpha for exponential smoothing
    public int? DenoiseWindowSize { get; set; } = null; // Not used for exponential smoothing, only for moving average

    // --- Frequency Calculation ---
    public bool Frequency { get; set; } = false;
    public int FrequencyWindow { get; set; } = 1000;      // milliseconds

    // --- Velocity Calculation ---
    public bool Velocity { get; set; } = true;
    public int? VelocityDataFrequency { get; set; } = 60; // Hz (samples per second)
    public int? VelocityWindowMs { get; set; } = 100;     // Half-window for smoothing

    // --- Velocity Threshold Classification ---
    public bool Classify { get; set; } = true;
    public double? VelocityThreshold { get; set; } = 30; // degrees/second

    // --- Merge Fixations ---
    public bool Merge { get; set; } = true;
    public int? MergeMaxTimeMs { get; set; } = 75;         // ms between fixations
    public double? MergeMaxAngleDeg { get; set; } = 0.5;   // degrees between fixations

    // --- Discard Short Fixations ---
    public bool Discard { get; set; } = true;
    public int? DiscardMinDurationMs { get; set; } = 100;  // minimum duration in ms
}
