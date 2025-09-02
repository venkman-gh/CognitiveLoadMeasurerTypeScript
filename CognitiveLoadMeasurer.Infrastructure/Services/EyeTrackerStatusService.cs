using CognitiveLoadMeasurer.Domain.Factories;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using Tobii.Research;

namespace CognitiveLoadMeasurer.Infrastructure.Services
{
    public class EyeTrackerStatusService : IEyeTrackerStatusService
    {
        private readonly IAppLogger appLogger;

        public EyeTrackerStatusService(IAppLogger appLogger)
        {
            this.appLogger=appLogger;
        }
        public async Task<EyeTrackerStatusResult> CheckConnectionAsync()
        {
            try
            {
                var eyeTrackers = await EyeTrackingOperations.FindAllEyeTrackersAsync();
                if (eyeTrackers.Any())
                {
                    var tracker = eyeTrackers.First();
                    var found = EyeTrackerStatusResultFactory.CreateConnected(tracker);
                    appLogger.LogInfo(found.Message);
                    return found;
                }

                var result = EyeTrackerStatusResultFactory.CreateNotFound();
                appLogger.LogError(result.Message);
                return result;
            }
            catch (BadImageFormatException)
            {
                var badImgEx = EyeTrackerStatusResultFactory.CreateError("Failed to initialize eyetracker. Are you running Windows on ARM?");
                appLogger.LogFatal(badImgEx.Message);
                return badImgEx;
            }
            catch (Exception)
            {
                var ex = EyeTrackerStatusResultFactory.CreateError("An error occurred while detecting the eyetracker.");
                appLogger.LogFatal(ex.Message);
                return ex;
            }
        }
    }

}
