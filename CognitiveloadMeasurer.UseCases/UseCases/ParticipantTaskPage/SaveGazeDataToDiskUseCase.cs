using CognitiveloadMeasurer.UseCases.UseCases.ParticipantTaskPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using Tobii.Research;

namespace CognitiveloadMeasurer.UseCases.UseCases.ParticipantTaskPage
{
    public class SaveGazeDataToDiskUseCase: ISaveGazeDataToDiskUseCase
    {
        private readonly IGazeDataService gazeDataService;

        public SaveGazeDataToDiskUseCase(IGazeDataService gazeDataService)
        {
            this.gazeDataService=gazeDataService;
        }

        public async Task<OperationResult> SaveGazeDataToDiskAsync(List<GazeDataEventArgs> gazeData, ParticipantTaskRecordedDataDto dto)
        {
            if (gazeData == null || dto == null)
                return OperationResult.FailureResult("Invalid input data.");

            return await gazeDataService.SaveGazeDataToFileAsync(gazeData, dto.GazeDataFilePath);
        }

    }
}