using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories.EyeTrackers
{
    public interface IParticipantTaskRecordedDataFactory
    {
        ParticipantTaskRecordedData Create(Guid id, string gazeDataPath, string screenshotPath, string gazeToolkitOutputFilePath, string emotivCortexOutputFolderPath, string EmotivStreamsRecorded, DateTime recordedAt, Guid participantTaskId, ParticipantTask participantTask);
    }

}
