using CognitiveloadMeasurer.UseCases.UseCases.ParticipantTaskPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using System.Diagnostics;

namespace CognitiveloadMeasurer.UseCases.UseCases.ParticipantTaskPage
{
    public class StartOrStopCollectingEmotivCortexDataUseCase: IStartOrStopCollectingEmotivCortexDataUseCase
    {

        private readonly IFileDirectoryManager fileDirectoryManager;
        private readonly IEmotivDataRecorder emotivDataRecorder;
        private readonly IAppLogger appLogger;

        public StartOrStopCollectingEmotivCortexDataUseCase(
            IFileDirectoryManager fileDirectoryManager,
            IEmotivDataRecorder emotivDataRecorder,
            IAppLogger appLogger
            )
        {
            this.fileDirectoryManager=fileDirectoryManager;
            this.emotivDataRecorder=emotivDataRecorder;
            this.appLogger=appLogger;
        }

        public async Task<bool> StartAsync(string pathToEmotivCortexOutputFolder, string recordingFileName, IEnumerable<EmotivStreamOption> selectedStreams, TimestampFormat timeStampFormat)
        {
            var result = fileDirectoryManager.EnsureDirectoryCreated(pathToEmotivCortexOutputFolder);
            if (!result.Success)
            {
                appLogger.LogError($"⚠️ unable to create folder: {pathToEmotivCortexOutputFolder}");
                return false;
            }
            var selectedKeys = selectedStreams
                .Where(s => s.IsSelected)
                .Select(s => s.Key);

            if (!selectedKeys.Any())
            {
                appLogger.LogError("No streams selected to record.");
                return false;
            }
            try
            {
                appLogger.LogInfo($"Logging Emotiv streams in timestampformat {timeStampFormat.ToString()}");
                emotivDataRecorder.Reset(); //flushes locally stored collected data, like the selected keys
                return await emotivDataRecorder.StartRecordingAsync(pathToEmotivCortexOutputFolder, recordingFileName, selectedKeys, timeStampFormat);
            }
            catch (Exception ex)
            {
                appLogger.LogFatal("⚠️ Could not start Emotiv headset recording: " + ex.Message);
                return false;
            }
        }


        public async Task StopAsync()
        {
            try
            {
                await emotivDataRecorder.StopRecordingAsync();
            }
            catch (Exception ex)
            {
                appLogger.LogFatal($"⚠️ Failed to stop Emotiv recording: {ex.Message}");
            }
        }
    }
}





