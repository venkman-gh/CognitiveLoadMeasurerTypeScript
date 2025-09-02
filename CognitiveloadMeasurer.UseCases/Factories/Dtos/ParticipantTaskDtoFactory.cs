using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;



namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos
{
    public class ParticipantTaskDtoFactory: IParticipantTaskDtoFactory
    {
        public ParticipantTaskDto Create(Guid id, double windowWidth, double windowHeight, TimeSpan duration, int nrOfClicks, DateTime dateTime, Guid participantDtoId, Guid participantExperimentDtoId, Guid taskId, Guid participantTaskRecordedDataDtoId)
        {
            return new ParticipantTaskDto()
            {
                ParticipantTaskDtoId = id,
                WindowWidth = windowWidth,
                WindowHeight = windowHeight,
                Duration = duration,
                NrOfClicks = nrOfClicks,
                DateTime = dateTime,
                ParticipantDtoId = participantDtoId,
                ParticipantExperimentDtoId = participantExperimentDtoId,
                TaskConfigurationDtoId = taskId,
                ParticipantTaskRecordedDataDtoId  =  participantTaskRecordedDataDtoId
            };
        }

        public ParticipantTaskDto Create(Guid id, double windowWidth, double windowHeight, TimeSpan duration, int nrOfClicks, DateTime dateTime, Guid participantDtoId, ParticipantDto participantdto, Guid participantExperimentDtoId, Guid taskId, TaskConfigurationDto taskConfigurationDto, Guid participantTaskRecordedDataDtoId)
        {
            return new ParticipantTaskDto()
            {
                ParticipantTaskDtoId = id,
                WindowWidth = windowWidth,
                WindowHeight = windowHeight,
                DateTime = dateTime,
                Duration = duration,
                NrOfClicks = nrOfClicks,
                ParticipantDtoId = participantDtoId,
                ParticipantDto = participantdto,
                ParticipantExperimentDtoId = participantExperimentDtoId,
                TaskConfigurationDtoId = taskId,
                TaskConfigurationDto = taskConfigurationDto,
                ParticipantTaskRecordedDataDtoId  = participantTaskRecordedDataDtoId
            };
        }

    }
}
