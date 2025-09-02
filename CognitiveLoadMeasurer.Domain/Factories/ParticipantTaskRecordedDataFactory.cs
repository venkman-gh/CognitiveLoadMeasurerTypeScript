using CognitiveLoadMeasurer.UseCases.Factories.EyeTrackers;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories
{
    public class ParticipantTaskRecordedDataFactory : IParticipantTaskRecordedDataFactory
    {


        public ParticipantTaskRecordedData Create(Guid id, string gazeDataPath, string screenshotPath, string gazeToolkitOutputFilePath, string emotivCortexOutputFolderPath, string eEmotivStreamsSelected, DateTime recordedAt, Guid participantTaskId, ParticipantTask participantTask)
        {
            return new ParticipantTaskRecordedData
            {
                Id = id,
                GazeDataFilePath = gazeDataPath,
                ScreenshotFilePath = screenshotPath,
                GazeToolkitOutputFilePath = gazeToolkitOutputFilePath,
                EmotivCortexOutputFolderPath = emotivCortexOutputFolderPath,
                EmotivStreamsSelected = eEmotivStreamsSelected,
                RecordedAt = recordedAt,
                ParticipantTaskId = participantTaskId,
                ParticipantTask = participantTask
            };
        }
    }       
}
