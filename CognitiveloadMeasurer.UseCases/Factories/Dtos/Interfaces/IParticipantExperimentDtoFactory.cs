using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces
{
    public interface IParticipantExperimentDtoFactory
    {
        public ParticipantExperimentDto Create(Guid id, Guid participantId, Guid experimentId, List<ParticipantTask> participantTasks);
    }
}
