using CognitiveLoadMeasurer.Domain.Models.Emotiv;

namespace CognitiveloadMeasurer.UseCases.UseCases.ParticipantTaskPage.Interfaces
{
    public interface IStartOrStopCollectingEmotivCortexDataUseCase
    {
        Task<bool> StartAsync(string folderName, string recordingFileName, IEnumerable<EmotivStreamOption> selectedStreams, TimestampFormat timeStampFormat);
        Task StopAsync();
    }
}