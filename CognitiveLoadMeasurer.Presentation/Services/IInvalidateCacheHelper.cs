namespace CognitiveLoadMeasurer.Presentation.Services
{
    public interface IInvalidateCacheHelper
    {
        void InvalidateCacheByTaskConfigId(Guid taskconfigId);
        Task InvalidateCacheByShapeImageIdAsync(Guid shapeImageId);
    }
}