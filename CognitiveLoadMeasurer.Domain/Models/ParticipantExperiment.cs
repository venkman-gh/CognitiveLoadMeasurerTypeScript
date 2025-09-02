namespace CognitiveLoadMeasurer.Domain.Models
{
    public class ParticipantExperiment: BaseEntity
    {
        public Guid ParticipantId { get; set; }
        public Participant Participant { get; set; }
        public Guid ExperimentId { get; set; }
        public Experiment Experiment { get; set; }
        public List<ParticipantTask> ParticipantTasks { get; set; }
    }

}
