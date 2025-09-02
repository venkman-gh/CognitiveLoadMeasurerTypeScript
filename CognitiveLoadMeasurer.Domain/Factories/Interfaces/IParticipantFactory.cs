using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories.Interfaces
{
    public interface IParticipantFactory
    {
        Participant Create(Guid id, string name);
    }
}
