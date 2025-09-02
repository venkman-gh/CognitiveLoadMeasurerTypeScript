namespace CognitiveLoadMeasurer.UseCases.Models.Dtos
{
    public partial class ExperimentDto
    {

        public Guid ExperimentId { get; set; }
        public DateTime CreatedAt { get; set; }

        public string Title { get; set; }
        public string? Description { get; set; }
        public string? DebriefingDescription { get; set; }
        public int GridComplexityBaselineSize { get; set; }
        public Guid CreatedBy { get; set; } // Foreign key to Researcher
        public ResearcherDto CreatorDto { get; set; } // Navigation property
        public bool IsCompleted { get; set; } // If true, no other tasks can be added or participants can participate in the experiment 
        public bool RandomizeTasks { get; set; }
        public List<ExperimentTaskDto> ExperimentTasksDto { get; set; }
        public List<ParticipantExperimentDto> ParticipantsInExperimentDto { get; set; }
    }
}
