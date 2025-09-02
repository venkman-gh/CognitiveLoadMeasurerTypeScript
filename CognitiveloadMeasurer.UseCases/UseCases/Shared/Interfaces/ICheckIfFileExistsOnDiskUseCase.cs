namespace CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces
{
    public interface ICheckIfFileExistsOnDiskUseCase
    {
        bool Execute(string path);
    }
}