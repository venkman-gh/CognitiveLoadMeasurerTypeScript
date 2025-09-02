using CognitiveLoadMeasurer.UseCases.Factories.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories
{
    public class ParticipantTaskFactory: IParticipantTaskFactory
    {
        public ParticipantTask Create(Guid id, double windowWidth, double windowHeight, TimeSpan duration, int nrOfClicks, double relativeTime, DateTime dateTime, Guid participantId, Guid participantExperimentId, Guid taskId, Guid participantTaskRecordedDataId)
        {
            return new ParticipantTask()
            {
                Id = id,
                WindowWidth = windowWidth,
                WindowHeight = windowHeight,
                DateTime = dateTime,
                Duration = duration,
                NrOfClicks = nrOfClicks,
                ParticipantId = participantId,
                ParticipantExperimentId = participantExperimentId,
                TaskConfigurationId = taskId,
                ParticipantTaskRecordedDataId = participantTaskRecordedDataId
            };
        }
    }
}

