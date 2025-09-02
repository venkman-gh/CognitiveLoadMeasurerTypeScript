namespace CognitiveLoadMeasurer.UseCases.Models.Dtos
{
    public class ExperimentTaskDto
    {
        public Guid ExperimentTaskId { get; set; }
        public ExperimentDto ExperimentDto {  get; set; }
        public Guid ExperimentId { get; set; }
        public TaskConfigurationDto TaskConfigurationDto { get; set; }
        public Guid TaskConfigurationId { get; set; }
    }
}
