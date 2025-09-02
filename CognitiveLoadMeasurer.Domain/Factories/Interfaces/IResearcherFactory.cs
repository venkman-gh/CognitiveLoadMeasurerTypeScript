using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories.Interfaces
{
    public interface IResearcherFactory
    {
        Researcher Create(Guid id, string firstName, string lastName);
    }
}
