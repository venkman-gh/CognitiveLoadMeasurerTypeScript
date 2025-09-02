using CognitiveLoadMeasurer.UseCases.Factories.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories
{
    public class ExperimentTaskFactory : IExperimentTaskFactory
    {
        public ExperimentTask Create(Guid id, Guid experimentId, Guid taskId)
        {
           return new ExperimentTask () 
           {
               Id = id,
               ExperimentId = experimentId, 
               TaskConfigurationId = taskId 
           };
        }
    }
}
