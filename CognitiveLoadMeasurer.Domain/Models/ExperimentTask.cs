
namespace CognitiveLoadMeasurer.Domain.Models
{
    public class ExperimentTask: BaseEntity
    {
        public Experiment Experiment {  get; set; }
        public Guid ExperimentId { get; set; }
        
        public TaskConfiguration TaskConfiguration { get; set; }
        public Guid TaskConfigurationId { get; set; }
    }
}
