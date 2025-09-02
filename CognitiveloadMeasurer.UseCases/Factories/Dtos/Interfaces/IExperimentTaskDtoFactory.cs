using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces
{
    public interface IExperimentTaskDtoFactory
    {
        ExperimentTaskDto CreateBasic(Guid id, Guid experimentId, Guid taskConfigurationId);
        ExperimentTaskDto CreateWithTaskConfiguration(Guid id, Guid experimentId, Guid taskConfigurationId, TaskConfiguration taskConfiguration);
    }
}
