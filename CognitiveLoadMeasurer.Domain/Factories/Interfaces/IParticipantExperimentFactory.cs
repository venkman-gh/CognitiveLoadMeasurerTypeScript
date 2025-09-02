using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories.Interfaces
{
    public interface IParticipantExperimentFactory
    {
        public ParticipantExperiment Create(Guid id, Guid participantId, Guid experimentId);

    }
}