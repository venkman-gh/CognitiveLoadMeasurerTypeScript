namespace CognitiveLoadMeasurer.UseCases.Models.Dtos
{
    public class ShapeImageDto
    {
        public Guid ShapeImageDtoId { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string FileExtension { get; set; }
        public byte[] Data { get; set; }

    }
}
