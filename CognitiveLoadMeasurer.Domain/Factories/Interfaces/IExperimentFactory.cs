using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories.Interfaces
{
    public interface IExperimentFactory
    {
        Experiment Create(Guid id, string title, string description, string debriefingDescription, int maxGridSize, Guid createdBy, List<ExperimentTask> experimentTasks, List<ParticipantExperiment> participantsInExperiment);
        

    }

}
