using CognitiveLoadMeasurer.UseCases.Models.Dtos;


namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces
{
    public interface IResearcherDtoFactory
    {
        ResearcherDto Create(Guid id, string firstName, string lastName);

    }
}
