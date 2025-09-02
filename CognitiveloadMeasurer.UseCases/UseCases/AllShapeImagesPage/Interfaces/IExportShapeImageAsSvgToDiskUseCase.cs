namespace CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage.Interfaces
{
    public interface IExportShapeImageAsSvgToDiskUseCase
    {
        Task ExecuteAsync(byte[] data, string folderPath, string fileName);
    }
}