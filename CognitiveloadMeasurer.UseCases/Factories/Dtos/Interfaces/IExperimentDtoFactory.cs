using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces
{
    public interface IExperimentDtoFactory
    {
        ExperimentDto CreateEmpty(Guid createdBy);
        ExperimentDto CreateBasic(Experiment experiment);
        ExperimentDto CreateCore(Experiment experiment);
        ExperimentDto CreateFull(Experiment experiment);
    }
}
