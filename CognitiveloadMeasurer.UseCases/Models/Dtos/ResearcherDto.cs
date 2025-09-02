namespace CognitiveLoadMeasurer.UseCases.Models.Dtos
{
    public partial class ResearcherDto
    {
        public Guid ResearcherDtoId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => FirstName + " " + LastName;
        public ICollection<ExperimentDto> CreatedExperiments { get; set; } 


    }
}
