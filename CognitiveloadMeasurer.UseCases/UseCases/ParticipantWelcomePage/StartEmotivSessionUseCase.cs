using CognitiveloadMeasurer.UseCases.UseCases.ParticipantWelcomePage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.ParticipantWelcomePage
{
    public class StartEmotivSessionUseCase : IStartEmotivSessionUseCase
    {
        private readonly IEmotivStreamManager emotivStreamManager;
        private readonly IEmotivDataRecorder emotivDataRecorder;

        public StartEmotivSessionUseCase(IEmotivStreamManager emotivStreamManager, IEmotivDataRecorder emotivDataRecorder)
        {
            this.emotivStreamManager = emotivStreamManager;
            this.emotivDataRecorder = emotivDataRecorder;
        }

        public async Task<bool> ExecuteAsync(IEnumerable<EmotivStreamOption> selectedStreams)
        {
            var selectedKeys = selectedStreams
                .Where(s => s.IsSelected)
                .Select(s => s.Key);

            if (!selectedKeys.Any())
                return false;

            // 🧠 Wire up event handlers BEFORE starting session.
            // This ensures we don't miss any early events like OnStreamSubscribed,
            // which could otherwise fire before the recorder has subscribed to them.
            emotivDataRecorder.WireUpToStreamEvents(emotivStreamManager);

            var sessionStarted = await emotivStreamManager.StartSessionAsync(selectedKeys);

            if (!sessionStarted)
            {
                // 🚫 Clean up if session fails — unsubscribe to prevent leaks or duplicate wiring.
                emotivDataRecorder.UnwireFromStreamEvents(emotivStreamManager);
                return false;
            }

            return true;
        }
    }

}
