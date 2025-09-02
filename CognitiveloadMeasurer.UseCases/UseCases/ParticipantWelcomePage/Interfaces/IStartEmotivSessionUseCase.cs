using CognitiveLoadMeasurer.Domain.Models.Emotiv;

namespace CognitiveloadMeasurer.UseCases.UseCases.ParticipantWelcomePage.Interfaces
{
    public interface IStartEmotivSessionUseCase
    {
        Task<bool> ExecuteAsync(IEnumerable<EmotivStreamOption> selectedStreams);
    }
}