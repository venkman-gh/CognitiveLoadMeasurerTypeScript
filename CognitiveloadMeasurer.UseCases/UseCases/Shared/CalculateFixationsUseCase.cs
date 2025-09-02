using CognitiveloadMeasurer.UseCases.Services.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using System.Text.Json;

namespace CognitiveloadMeasurer.UseCases.UseCases.Shared
{
    public class CalculateFixationsUseCase: ICalculateFixationsUseCase
    {
        private readonly IParticipantTaskRecordedDataRepository participantTaskRecordedDataRepository;
        private readonly IGazeDataFilterService gazeDataFilterService;
        private readonly ILocalAppSettings localAppSettings;
        private readonly IFileDirectoryManager fileDirectoryManager;

        public CalculateFixationsUseCase(
            IParticipantTaskRecordedDataRepository participantTaskRecordedDataRepository, 
            IGazeDataFilterService gazeDataFilterService,
            ILocalAppSettings localAppSettings,
            IFileDirectoryManager fileDirectoryManager
            )
        {
            this.participantTaskRecordedDataRepository=participantTaskRecordedDataRepository;
            this.gazeDataFilterService=gazeDataFilterService;
            this.localAppSettings=localAppSettings;
            this.fileDirectoryManager=fileDirectoryManager;
        }
        public async Task<OperationResult> ExecuteAsync(Guid participantTaskId, string inputFile, string outputFile)
        {
            var pTaskRecData = await participantTaskRecordedDataRepository.GetByIdAsync(participantTaskId);
            if (!pTaskRecData.Success )
            {
                return OperationResult.FailureResult(pTaskRecData.Message);
            }
            var pathToGazeToolkitOutput = pTaskRecData.Data.GazeToolkitOutputFilePath;


            return await gazeDataFilterService.ApplyFilterPipelineAsync(inputFile, outputFile, localAppSettings.GetGazeFilterOptions());

        }

        public async Task<OperationResult> ExecuteAsync(string folderPath)
        {
            //This will find the first json in the folder that contains an array with LeftEye and RightEye
            var gazeDataJson = fileDirectoryManager.GetJsonFilePath(folderPath, root =>
            {
                if (root.ValueKind != JsonValueKind.Array)
                    return false;

                var firstElement = root.EnumerateArray().FirstOrDefault();

                if (firstElement.ValueKind != JsonValueKind.Object)
                    return false;

                return firstElement.TryGetProperty("LeftEye", out _) &&
                       firstElement.TryGetProperty("RightEye", out _);
            });

            if (gazeDataJson == null)
                return OperationResult.FailureResult("No json found on disk containing LeftEye and RightEye data");

            var inputFileName = Path.GetFileNameWithoutExtension(gazeDataJson);
            var outputFile = Path.Combine(folderPath, inputFileName + "_eyeMovements.json");
            return await gazeDataFilterService.ApplyFilterPipelineAsync(gazeDataJson, outputFile, localAppSettings.GetGazeFilterOptions());
        }
    }
}
