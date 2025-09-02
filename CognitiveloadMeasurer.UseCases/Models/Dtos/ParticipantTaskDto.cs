namespace CognitiveLoadMeasurer.UseCases.Models.Dtos
{
    public class ParticipantTaskDto
    {
        public Guid ParticipantTaskDtoId { get; set; }
        public double WindowWidth { get; set; }
        public double WindowHeight { get; set; }
        public DateTime DateTime { get; set; }
        public TimeSpan Duration { get; set; }
        public int NrOfClicks { get; set; }
        public double RelativeTime { get; set; }
        public Guid ParticipantDtoId { get; set; }
        public ParticipantDto ParticipantDto { get; set; }

        public Guid ParticipantExperimentDtoId { get; set; }
        public ParticipantExperimentDto ParticipantExperimentDto { get; set; }
        public Guid TaskConfigurationDtoId { get; set; }
        public TaskConfigurationDto TaskConfigurationDto { get; set; }
        public Guid ParticipantTaskRecordedDataDtoId { get; set; }
        public ParticipantTaskRecordedDataDto ParticipantTaskRecordedDataDto { get; set; }
    }
} 
