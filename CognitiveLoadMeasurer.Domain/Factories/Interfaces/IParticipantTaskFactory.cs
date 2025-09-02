using CognitiveLoadMeasurer.Domain.Models;


namespace CognitiveLoadMeasurer.UseCases.Factories.Interfaces
{
    public interface IParticipantTaskFactory
    {
        ParticipantTask Create(Guid id, double windowWidth, double windowHeight, TimeSpan duration, int nrOfClicks, double relativeTime, DateTime dateTime, Guid participantId, Guid participantExperimentId, Guid taskId, Guid gazeDataFileId);
    }
}
