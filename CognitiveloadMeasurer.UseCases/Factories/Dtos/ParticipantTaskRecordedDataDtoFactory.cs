using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos.EyeTrackers
{
    public class ParticipantTaskRecordedDataDtoFactory : IParticipantTaskRecordedDataDtoFactory
    {
        public ParticipantTaskRecordedDataDto Create(Guid id, string gazeDataPath, string screenshotPath, string gazeToolkitOutputFilePath, string emotivCortexOutputFolderPath, string emotivStreamsSelected, DateTime recordedAt, Guid participantTaskId)
        {
            return new ParticipantTaskRecordedDataDto
            {
                ParticipantTaskRecordedDataDtoId = id,
                GazeDataFilePath = gazeDataPath,
                ScreenshotFilePath = screenshotPath,
                GazeToolkitOutputFilePath = gazeToolkitOutputFilePath,
                EmotivCortexOutputFolderPath = emotivCortexOutputFolderPath,
                EmotivStreamsSelected = emotivStreamsSelected,
                RecordedAt = recordedAt,
                ParticipantTaskId = participantTaskId
            };
        }

    }
}
