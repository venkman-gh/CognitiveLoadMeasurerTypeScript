namespace CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs.Charts;


public class ParticipantTaskChartInputDto
{
    public string TaskNr { get; set; } = string.Empty;
    public double DurationInSeconds { get; set; }
    public int NrOfClicks { get; set; }
    public string ParticipantName { get; set; } = string.Empty;
    public double ComplexityScore { get; set; }
    public DateTime Timestamp { get; set; }
}
