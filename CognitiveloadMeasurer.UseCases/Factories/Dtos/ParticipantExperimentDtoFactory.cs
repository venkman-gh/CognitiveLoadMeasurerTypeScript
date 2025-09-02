using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos
{
    public class ParticipantExperimentDtoFactory : IParticipantExperimentDtoFactory
    {
        private readonly IParticipantTaskDtoFactory participantTaskDtoFactory;

        public ParticipantExperimentDtoFactory(IParticipantTaskDtoFactory participantTaskDtoFactory)
        {
            this.participantTaskDtoFactory = participantTaskDtoFactory;
        }

        public ParticipantExperimentDto Create(Guid id, Guid participantId, Guid experimentId, List<ParticipantTask> participantTasks)
        {
            var dto = new ParticipantExperimentDto
            {
                ParticipantExperimentDtoId = id,
                ParticipantDtoId = participantId,
                ExperimentDtoId = experimentId,
                ParticipantTasksDto = new List<ParticipantTaskDto>()
            };

            if (participantTasks != null)
            {
                foreach (var pt in participantTasks)
                {
                    if (pt != null)
                    {
                        dto.ParticipantTasksDto.Add(participantTaskDtoFactory.Create(
                            pt.Id,
                            pt.WindowWidth,
                            pt.WindowHeight,
                            pt.Duration,
                            pt.NrOfClicks,
                            pt.DateTime,
                            pt.ParticipantId,
                            pt.ParticipantExperimentId,
                            pt.TaskConfigurationId,
                            pt.ParticipantTaskRecordedDataId
                        ));
                    }
                }
            }

            return dto;
        }
    }
}
