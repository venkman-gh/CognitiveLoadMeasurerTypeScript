using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;


namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos
{
    public class ParticipantDtoFactory: IParticipantDtoFactory
    {
        public ParticipantDto Create(Guid id, string name)
        {
            return new ParticipantDto
            {
                ParticipantDtoId = id,
                Name = name
            };
        }
    }
}

