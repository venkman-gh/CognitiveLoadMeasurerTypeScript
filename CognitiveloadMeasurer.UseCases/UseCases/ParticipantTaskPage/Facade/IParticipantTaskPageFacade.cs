using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.UseCases.PartipantTaskPage.Facade
{
    public interface IParticipantTaskPageFacade
    {
        /// <summary>
        /// Gets the Experiment Dto.
        /// </summary>
        public Task<OperationResult<ExperimentDto>> GetExperimentAsync(Guid experimentId);
        /// <summary>
        /// Gets the ParticipantDto.
        /// </summary>
        public Task<OperationResult<ParticipantDto>> GetParticipantASync(Guid participantId);
        /// <summary>
        /// Gets the TaskConfigurationDto.
        /// </summary>
        public Task<OperationResult<TaskConfigurationDto>> GetTaskConfigurationDtoAsync(Guid taskId);
        /// <summary>
        /// Sets the Windowsize of the app to the one stored in the experiment.
        /// </summary>
      //  public Task<bool> SetAppSizeAsync(Guid experimentId);
        /// <summary>
        /// Persists the task results.
        /// </summary>
        Task<List<OperationResult>> SaveTaskResultsAsync(Guid experimentId, Guid participantId, Guid taskId, Guid participantTaskId, double windowWidth, double windowHeight, TimeSpan duration, int nrOfClicks, TaskConfigurationDto config, string pathToEmotivCortexOutputFolder, IEnumerable<EmotivStreamOption> streamsSelected, bool eyeTrackerDetected);
        /// <summary>
        /// Path to the folder where the emotiv Cortex stores the file containing the recorded data
        /// </summary>
        /// <param name="folderName"></param>
        /// <returns>path to folder that holds the recorded Emotiv Cortex data </returns>
        string GetPathToEmotivCortexOutputFolder(string folderName);
        /// <summary>
        /// Starts collecting gaze data by subscribing to the GazeData event.
        /// </summary>
        /// <param name="onDataCollected"></param>
        Task<bool> StartCollectingGazeDataAsync();
        /// <summary>
        /// Stops collecting gaze data by unsubscribing from the GazeData event.
        /// </summary>
        /// <param name="onDataCollected"></param>
        Task StopCollectingGazeDataAsync();
        Task<bool> StartCollectingEmotivCortexDataAsync(string folderName, string recordingFileName, IEnumerable<EmotivStreamOption> selectedStreams, TimestampFormat timestampFormat);
        Task StopCollectingEmotivCortexDataAsync();

    }
}