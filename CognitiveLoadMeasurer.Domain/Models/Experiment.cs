
namespace CognitiveLoadMeasurer.Domain.Models
{
    public class Experiment: BaseEntity
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public string? DebriefingDescription { get; set; }
        public Guid CreatedBy { get; set; } // Foreign key to Researcher
        public Researcher Creator { get; set; } // Navigation property
        public bool IsCompleted { get; set; } // If true, no other tasks can be added or participants can participate in the experiment 
        public bool RandomizeTasks { get; set; }
        public int GridComplexityBaselineSize { get; set; }

        public List<ExperimentTask> ExperimentTasks { get; set; }
        public List<ParticipantExperiment> ParticipantsInExperiment { get; set; }
    }
}
