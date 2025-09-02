namespace CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces
{
    public interface ICollectGazeDataUseCase
    {
        Task<bool> StartAsync();
        Task StopAsync();

    }
}
