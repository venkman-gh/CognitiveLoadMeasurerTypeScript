using CognitiveloadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs.Charts;

namespace CognitiveLoadMeasurer.UseCases.Mappers;

public static class ParticipantTaskExportMapper
{
    public static List<ParticipantTaskChartInputDto> ToChartInputDtos(this List<ParticipantTaskFlatExportDto> exports)
    {
        return exports.Select(e => new ParticipantTaskChartInputDto
        {
            TaskNr = e.TaskNr,
            DurationInSeconds = e.Duration.TotalSeconds,
            ParticipantName = e.ParticipantName,
            ComplexityScore = e.TaskComplexityScore,
            Timestamp = e.DateTime,
            NrOfClicks = e.NrOfClicks 
        }).ToList();
    }

}
