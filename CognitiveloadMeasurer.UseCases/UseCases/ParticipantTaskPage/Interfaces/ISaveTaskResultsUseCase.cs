using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.UseCases.ParticipantTaskPage.Interfaces
{
    public interface ISaveTaskResultsUseCase
    {

        Task<List<OperationResult>> ExecuteAsync(
         Guid experimentId, Guid participantId, Guid taskId, Guid participantTaskId, double windowWidth, double windowHeight,
         TimeSpan duration, int nrOfClicks, 
         TaskConfigurationDto taskConfigDto, string pathToEmotivCortexOutputFolder, IEnumerable<EmotivStreamOption> streamsSelected, bool eyeTrackerDetected);
    }
}