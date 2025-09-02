using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories.Interfaces
{
    public interface IExperimentTaskFactory
    {
        ExperimentTask Create(Guid id, Guid experimentId, Guid taskId);

    }
}
