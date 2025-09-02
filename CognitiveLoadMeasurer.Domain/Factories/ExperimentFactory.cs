using CognitiveLoadMeasurer.UseCases.Factories.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories
{
    public class ExperimentFactory : IExperimentFactory
    {
        public Experiment Create(Guid id, string title, string description, string debriefingDescription, int gridComplexityBaselineSize, Guid createdBy, List<ExperimentTask> experimentTasks, List<ParticipantExperiment> participantsInExperiment )
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentNullException("Experiment.Id is empty Guid!");
            }

            return new Experiment
            {
                Id = id,
                Title = title,
                Description = description,
                DebriefingDescription = debriefingDescription,
                GridComplexityBaselineSize = gridComplexityBaselineSize,
                CreatedBy = createdBy,
                IsCompleted = false,
                ExperimentTasks = experimentTasks ?? new List<ExperimentTask>(),
                ParticipantsInExperiment = participantsInExperiment ?? new List<ParticipantExperiment>()


            };
        }


    }
}
