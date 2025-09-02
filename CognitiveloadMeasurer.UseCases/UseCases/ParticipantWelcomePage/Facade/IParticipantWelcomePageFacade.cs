using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using Tobii.Research;

namespace CognitiveLoadMeasurer.UseCases.UseCases.ParticipantWelcomePage.Facade
{
    public interface IParticipantWelcomePageFacade
    {
        Task<bool> StartEmotivSessionAsync(IEnumerable<EmotivStreamOption> selectedStreams);
        Task<bool> StartCollectingGazeDataAsync();
        Task StopCollectingGazeDataAsync();
        Task<OperationResult<ExperimentDto>> GetExperimentDtoAsync(Guid expId);
        Task<OperationResult<ParticipantDto>> GetParticipantDtoasync(Guid pId);
        Task<OperationResult<List<ExperimentTaskDto>>> GetTasksInExperimentAsync(Guid expId, bool includeTaskConfiguration);

    }
}