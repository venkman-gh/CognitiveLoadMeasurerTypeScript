using CognitiveloadMeasurer.UseCases.UseCases.ParticipantTaskPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.ParticipantTaskPage.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.PartipantTaskPage.Facade
{
    public class ParticipantTaskPageFacade : IParticipantTaskPageFacade
    {
        private readonly ILoadParticipantTaskDataUseCase _loadDataUseCase;
        private readonly ISaveTaskResultsUseCase _saveTaskResultsUseCase;
        private readonly ICollectGazeDataUseCase collectGazeDataUseCase;
        private readonly IStartOrStopCollectingEmotivCortexDataUseCase startOrStopCollectingEmotivCortexDataUseCase;
        private readonly IDataTransferService dataTransferService;
        private readonly ILocalAppSettings localAppSettings;

        public ParticipantTaskPageFacade(
            ILoadParticipantTaskDataUseCase loadDataUseCase,
            ISaveTaskResultsUseCase saveTaskResultsUseCase,
            ICollectGazeDataUseCase collectGazeDataUseCase,
            IStartOrStopCollectingEmotivCortexDataUseCase startOrStopCollectingEmotivCortexDataUseCase,
            IDataTransferService dataTransferService,
            ILocalAppSettings localAppSettings
            )
        {
            _loadDataUseCase = loadDataUseCase;
            _saveTaskResultsUseCase = saveTaskResultsUseCase;
            this.collectGazeDataUseCase=collectGazeDataUseCase;
            this.startOrStopCollectingEmotivCortexDataUseCase=startOrStopCollectingEmotivCortexDataUseCase;
            this.dataTransferService=dataTransferService;
            this.localAppSettings=localAppSettings;
        }

        public async Task<OperationResult<ExperimentDto>> GetExperimentAsync(Guid experimentId)
        {
            return await _loadDataUseCase.GetExperimentDtoAsync(experimentId);
        }

        public Task<OperationResult<ParticipantDto>> GetParticipantASync(Guid participantId)
        {
            return _loadDataUseCase.GetParticipantAsync(participantId);
        }

        public Task<OperationResult<TaskConfigurationDto>> GetTaskConfigurationDtoAsync(Guid taskId)
        {
            return _loadDataUseCase.GetTaskConfigurationDtoAsync(taskId);
        }

        public async Task<List<OperationResult>> SaveTaskResultsAsync(Guid experimentId, Guid participantId, Guid taskId, Guid participantTaskId, double windowWidth, double windowHeight, TimeSpan duration, int nrOfClicks, TaskConfigurationDto config, string pathToEmotivCortexOutputFolder, IEnumerable<EmotivStreamOption> selectedStreams, bool eyeTrackerDetected)
        {
            return await _saveTaskResultsUseCase.ExecuteAsync(experimentId, participantId, taskId, participantTaskId, windowWidth, windowHeight, duration, nrOfClicks, config, pathToEmotivCortexOutputFolder, selectedStreams, eyeTrackerDetected);
        }


        public async Task StopCollectingGazeDataAsync()
        {
           await this.collectGazeDataUseCase.StopAsync();
        }

        public async Task<bool> StartCollectingGazeDataAsync()
        {
             return await collectGazeDataUseCase.StartAsync();
        }

        public string GetPathToEmotivCortexOutputFolder(string folderName)
        {
            return dataTransferService.GetParticipantTaskFolderPath(localAppSettings.GetOutputFolder(), folderName);
        }

        public async Task<bool> StartCollectingEmotivCortexDataAsync(string pathToEmotivCortexOutputFolder, string recordingFileName, IEnumerable<EmotivStreamOption> selectedStreams, TimestampFormat timestampFormat)
        {
            return await startOrStopCollectingEmotivCortexDataUseCase.StartAsync(pathToEmotivCortexOutputFolder, recordingFileName, selectedStreams, timestampFormat);
        }


        public async Task StopCollectingEmotivCortexDataAsync()
        {
            await startOrStopCollectingEmotivCortexDataUseCase.StopAsync();
        }



    }
}