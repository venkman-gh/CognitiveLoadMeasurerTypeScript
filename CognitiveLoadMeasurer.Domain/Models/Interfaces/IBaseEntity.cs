namespace CognitiveLoadMeasurer.Domain.Models.Interfaces
{
    public interface IBaseEntity
    {
        Guid Id { get; set; }
        DateTime CreatedAt { get; set; }
        DateTime UpdateAt { get; set; }
    }
}
