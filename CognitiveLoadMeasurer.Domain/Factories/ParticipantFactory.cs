using CognitiveLoadMeasurer.UseCases.Factories.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories
{
    public class ParticipantFactory : IParticipantFactory
    {
        public Participant Create(Guid id, string name)
        {
            return new Participant
            {
                Id = id,
                Name = name
            };
        }
    }
}
