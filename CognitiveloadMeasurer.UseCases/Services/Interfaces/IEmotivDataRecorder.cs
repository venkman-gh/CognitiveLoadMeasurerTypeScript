using CognitiveLoadMeasurer.Domain.Models.Emotiv;

namespace CognitiveLoadMeasurer.UseCases.Services.Interfaces
{
    public interface IEmotivDataRecorder
    {
        Task<bool> StartRecordingAsync(string pathToRecording, string recordingName, IEnumerable<string> streams, TimestampFormat timeStampFormat);
        Task StopRecordingAsync();
        void Reset();
        void WireUpToStreamEvents(IEmotivStreamManager manager);
        void UnwireFromStreamEvents(IEmotivStreamManager manager);

    }
}