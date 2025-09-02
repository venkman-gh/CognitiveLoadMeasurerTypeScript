namespace CognitiveLoadMeasurer.UseCases.Models.Dtos
{
    public class ParticipantExperimentDto
    {
        public Guid ParticipantExperimentDtoId { get; set; }
        public Guid ParticipantDtoId { get; set; }
        public ParticipantDto ParticipantDto { get; set; }
        public Guid ExperimentDtoId { get; set; }
        public ExperimentDto ExperimentDto { get; set; }
        public List<ParticipantTaskDto> ParticipantTasksDto { get; set; }
    }

}
