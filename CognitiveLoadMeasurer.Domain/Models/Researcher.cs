

namespace CognitiveLoadMeasurer.Domain.Models
{
    public class Researcher: BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => FirstName + " " + LastName;
        public ICollection<Experiment> CreatedExperiments { get; set; } // Direct reference to created experiments

    }
}
