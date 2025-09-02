using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using Tobii.Research;

namespace CognitiveloadMeasurer.UseCases.UseCases.ParticipantTaskPage.Interfaces
{
    public interface ISaveGazeDataToDiskUseCase
    {
        Task<OperationResult> SaveGazeDataToDiskAsync(List<GazeDataEventArgs> gazeData, ParticipantTaskRecordedDataDto dto);
    }
}