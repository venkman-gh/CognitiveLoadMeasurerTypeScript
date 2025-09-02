using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;


namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces
{
    public interface IParticipantTaskRecordedDataDtoFactory
    {
        ParticipantTaskRecordedDataDto Create(Guid id, string gazeDataPath, string screenshotPath, string gazeToolkitOutputFilePath, string emotivCortexOutputFolderPath, string emotivStreamsSelected, DateTime recordedAt, Guid participantTaskId);
    }
}