using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;



namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos
{
    public class ResearcherDtoFactory : IResearcherDtoFactory
    {
        public ResearcherDto Create(Guid id, string firstName, string lastName)
        {
            return new ResearcherDto
            {
                ResearcherDtoId = id,
                FirstName = firstName,
                LastName = lastName,
                CreatedExperiments = new List<ExperimentDto>()
            };
        }
    }
}
