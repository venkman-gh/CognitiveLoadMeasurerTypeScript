using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces
{
    public interface IParticipantDtoFactory
    {
        ParticipantDto Create(Guid id, string name);

    }
}