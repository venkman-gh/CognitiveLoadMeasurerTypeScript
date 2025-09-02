using CognitiveLoadMeasurer.UseCases.Factories.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories
{
    public class ParticipantExperimentFactory : IParticipantExperimentFactory
    {
        public ParticipantExperiment Create(Guid id, Guid participantId, Guid experimentId)
        {
            return new ParticipantExperiment()
            {
                Id = id,
                ParticipantId = participantId,
                ExperimentId = experimentId,
                ParticipantTasks = new List<ParticipantTask>()
            };
        }
    }
}
