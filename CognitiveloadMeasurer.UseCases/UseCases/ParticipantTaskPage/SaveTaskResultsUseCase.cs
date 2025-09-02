using CognitiveloadMeasurer.UseCases.Helpers;
using CognitiveloadMeasurer.UseCases.UseCases.ParticipantTaskPage;
using CognitiveloadMeasurer.UseCases.UseCases.ParticipantTaskPage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.ParticipantTaskPage.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.ParticipantTaskPage
{
    public class SaveTaskResultsUseCase : ISaveTaskResultsUseCase
    {
        private readonly IExperimentRepository _experimentRepository;
        private readonly IParticipantTaskRepository _participantTaskRepository;
        private readonly IParticipantTaskRecordedDataRepository _participantTaskRecordedDataRepository;
        private readonly IParticipantTaskDtoFactory _participantTaskDtoFactory;
        private readonly IParticipantTaskRecordedDataDtoFactory _participantTaskRecordedDataDtoFactory;
        private readonly IDataTransferService _dataTransferService;
        private readonly IFileDirectoryManager _fileDirectoryManager;
        private readonly ILocalAppSettings appFolderService;
        private readonly ICalculateFixationsUseCase calculateFixationsUseCase;
        private readonly ISaveScreenshotToDiskUseCase saveScreenshotToDiskUseCase;
        private readonly ISaveGazeDataToDiskUseCase saveGazeDataToDiskUseCase;

        public SaveTaskResultsUseCase(
        IExperimentRepository experimentRepository,
        IParticipantTaskRepository participantTaskRepository,
        IParticipantTaskRecordedDataRepository participantTaskRecordedDataRepository,
        IParticipantTaskDtoFactory participantTaskDtoFactory,
        IParticipantTaskRecordedDataDtoFactory participantTaskRecordedDataDtoFactory,
        IDataTransferService dataTransferService,
        IFileDirectoryManager fileDirectoryManager,
        ILocalAppSettings appFolderService,
        ICalculateFixationsUseCase calculateFixationsUseCase,
        ISaveScreenshotToDiskUseCase saveScreenshotToDiskUseCase,
        ISaveGazeDataToDiskUseCase saveGazeDataToDiskUseCase
        )
        {
            _experimentRepository = experimentRepository;
            _participantTaskRepository = participantTaskRepository;
            _participantTaskRecordedDataRepository = participantTaskRecordedDataRepository;
            _participantTaskDtoFactory = participantTaskDtoFactory;
            _participantTaskRecordedDataDtoFactory = participantTaskRecordedDataDtoFactory;
            _dataTransferService = dataTransferService;
            _fileDirectoryManager = fileDirectoryManager;
            this.appFolderService=appFolderService;
            this.calculateFixationsUseCase=calculateFixationsUseCase;
            this.saveScreenshotToDiskUseCase=saveScreenshotToDiskUseCase;
            this.saveGazeDataToDiskUseCase=saveGazeDataToDiskUseCase;
        }

        public async Task<List<OperationResult>> ExecuteAsync(
         Guid experimentId, Guid participantId, Guid taskId, Guid participantTaskId, double windowWidth, double windowHeight,
         TimeSpan duration, int nrOfClicks,
         TaskConfigurationDto taskConfigDto, string pathToEmotivCortexOutputFolder, IEnumerable<EmotivStreamOption> selectedStreams, bool eyeTrackerDetected)
        {
            var results = new List<OperationResult>();

            // Step 1: Get the experiment
            var expDto = await _experimentRepository.GetExperimentWithExperimentTasksAsync(experimentId);
            if (!expDto.Success)
            {
                results.Add(OperationResult.FailureResult(expDto.Message));
                return results;
            }

            // Step 2: Find the current participant in the experiment
            var currentPE = expDto.Data.ParticipantsInExperimentDto
                .FirstOrDefault(p => p.ParticipantDtoId == participantId);
            if (currentPE == null)
            {
                results.Add(OperationResult.FailureResult("Participant could not be found in the experiment!"));
                return results;
            }

            var dirResults = _dataTransferService.GetParticipantTaskFolderPath(appFolderService.GetOutputFolder(), taskConfigDto.Nr);
            var folderCreated = _fileDirectoryManager.EnsureDirectoryCreated(dirResults);
            if (!folderCreated.Success)
                results.Add( OperationResult.FailureResult(folderCreated.Message));
            string gazeDataEventArgsJsonPath = Path.Combine(dirResults, $"{taskConfigDto.Nr}_id_{participantTaskId}.json");
            string screenshotPath = Path.Combine(dirResults, $"{taskConfigDto.Nr}_id_{participantTaskId}.png");
            string gazeToolkitOutputPath = Path.Combine(dirResults, $"{taskConfigDto.Nr}_id_{participantTaskId}_eyeMovements.json");

            var participantTaskRecordedDataDto = _participantTaskRecordedDataDtoFactory.Create(
                Guid.NewGuid(), gazeDataEventArgsJsonPath, screenshotPath, gazeToolkitOutputPath, pathToEmotivCortexOutputFolder, 
                EmotivFilePathHelper.GetStreamKeysAsCommaSeparatedString(selectedStreams),
                DateTime.UtcNow, participantTaskId);

            // Step 3: Create the ParticipantTaskDto
            var ptDto = _participantTaskDtoFactory.Create(
                participantTaskId,
                windowWidth,
                windowHeight,
                duration,
                nrOfClicks,
                DateTime.UtcNow,
                participantId,
                currentPE.ParticipantExperimentDtoId,
                taskId,
                participantTaskRecordedDataDto.ParticipantTaskRecordedDataDtoId);

            var screenshotResult = saveScreenshotToDiskUseCase.Execute(screenshotPath, ImageFormatType.Png);
            results.Add(screenshotResult);

            await Task.Delay(500);

            try
            {
                var pTaskResult = await _participantTaskRepository.SaveAsync(ptDto);
                if(!pTaskResult.Success)
                    results.Add(OperationResult.FailureResult($"{pTaskResult.Message}"));
            }
            catch (Exception ex)
            {
                results.Add(OperationResult.FailureResult($"Error saving participant task: {ex.Message}"));
            }

            try
            {
                var partTaskRecData = await _participantTaskRecordedDataRepository.SaveAsync(participantTaskRecordedDataDto);
                if (!partTaskRecData.Success)
                    results.Add(OperationResult.FailureResult($"{partTaskRecData.Message}"));
            }
            catch (Exception ex)
            {
                results.Add(OperationResult.FailureResult($"Error saving participant task recorded data: {ex.Message}"));
            }

            try
            {
                var gazeDataResult = await saveGazeDataToDiskUseCase.SaveGazeDataToDiskAsync(_dataTransferService.GazeDataEvents, participantTaskRecordedDataDto);
                results.Add(gazeDataResult);
            }
            catch (Exception ex)
            {
                results.Add(OperationResult.FailureResult($"Error saving gaze data: {ex.Message}"));
            }
            if (eyeTrackerDetected)
            {
                var fixationsResult = await calculateFixationsUseCase.ExecuteAsync(participantTaskId, gazeDataEventArgsJsonPath, gazeToolkitOutputPath);
                results.Add(fixationsResult);
            }

            return results;
        }


    }
}
