using CognitiveloadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveloadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos
{
    public class ParticipantTaskFlatExportDtoFactory : IParticipantTaskFlatExportDtoFactory
    {
        public ParticipantTaskFlatExportDto Create(
            Guid participantId,
            string participantName,
            ParticipantTaskDto task,
            TaskConfigurationDto taskConfigDto,
            ExperimentDto expDto
            )
        {
            return new ParticipantTaskFlatExportDto(
                ResearcherFirstName: expDto.CreatorDto.FirstName,
                ResearcherLastName: expDto.CreatorDto.LastName,
                ExperimentTitle: expDto.Title,
                ExperimentDescription: expDto.Description,
                ExperimentDebriefingDescription: expDto.DebriefingDescription,
                TaskId: taskConfigDto.TaskConfigurationDtoId,
                TaskNr: taskConfigDto.Nr,
                TaskDescription: taskConfigDto.Description,
                TaskRows: taskConfigDto.Rows,
                TaskColumns: taskConfigDto.Columns,
                TaskSolutionRow: taskConfigDto.SolutionRow,
                TaskSolutionColumn: taskConfigDto.SolutionColumn,
                TaskEnableEnimation: taskConfigDto.EnableAnimation,
                TaskComplexityScore: taskConfigDto.ComplexityScore,
                ParticipantId: participantId,
                ParticipantName: participantName,
                WindowWidth: task.WindowWidth,
                WindowHeight: task.WindowHeight,
                DateTime: task.DateTime,
                Duration: task.Duration,
                NrOfClicks: task.NrOfClicks
            );
        }

    }
}
