namespace CognitiveLoadMeasurer.Domain.Models
{
    public class ShapeImage: BaseEntity
    {
        public string FileName { get; set; }
        public string FileExtension { get; set; }
        public byte[] Data { get; set; }
    }
}
