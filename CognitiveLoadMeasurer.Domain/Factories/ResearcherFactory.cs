using CognitiveLoadMeasurer.UseCases.Factories.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;


namespace CognitiveLoadMeasurer.UseCases.Factories
{ 
    public class ResearcherFactory : IResearcherFactory
    {
        public Researcher Create(Guid id, string firstName, string lastName)
        {
            return new Researcher
            {
                Id = id,
                FirstName = firstName,
                LastName = lastName,
                CreatedExperiments = new List<Experiment>()
            };
        }
    }
}
