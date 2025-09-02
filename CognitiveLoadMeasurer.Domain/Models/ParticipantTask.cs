

namespace CognitiveLoadMeasurer.Domain.Models
{
    public class ParticipantTask: BaseEntity
    {
        public double WindowWidth { get; set; }
        public double WindowHeight { get; set; }
        public DateTime DateTime { get; set; }
        public TimeSpan Duration { get; set; }
        public int NrOfClicks { get; set; }
        public Guid ParticipantId { get; set; }

        public Guid ParticipantExperimentId { get; set; }
        public ParticipantExperiment ParticipantExperiment { get; set; }
        public Guid TaskConfigurationId { get; set; }
        public TaskConfiguration TaskConfiguration { get; set; }
        public Guid ParticipantTaskRecordedDataId { get; set; }
        public ParticipantTaskRecordedData ParticipantTaskRecordedData { get; set; }

    }
} 
