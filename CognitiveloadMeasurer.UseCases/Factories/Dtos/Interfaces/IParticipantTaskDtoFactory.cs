using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces
{
    public interface IParticipantTaskDtoFactory
    {
        ParticipantTaskDto Create(Guid id, double windowWidth, double windowHeight, TimeSpan duration, int nrOfClicks, DateTime dateTime, Guid participantId, Guid participantExperimentDtoId, Guid taskId, Guid gazeDataFileDtoId);
        ParticipantTaskDto Create(Guid id, double windowWidth, double windowHeight, TimeSpan duration, int nrOfClicks, DateTime dateTime, Guid participantId, ParticipantDto participantdto, Guid participantExperimentId, Guid taskId, TaskConfigurationDto taskConfigurationDto, Guid gazeDataFileDtoId);

    }
}
