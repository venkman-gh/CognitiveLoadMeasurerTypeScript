
namespace CognitiveLoadMeasurer.Domain.Models
{
    public class Participant: BaseEntity
    {
        public string Name { get; set; }
        //public Guid ParticipantExperimentId { get; set; } //een participant komt op precies één experiment voor
      //  public List<ParticipantExperiment> ParticipantExperiment { get; set; }

    }
}
