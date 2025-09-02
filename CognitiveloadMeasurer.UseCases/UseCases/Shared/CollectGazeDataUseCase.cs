using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces;
using Tobii.Research;

namespace CognitiveLoadMeasurer.UseCases.UseCases.Shared
{
    public class CollectGazeDataUseCase : ICollectGazeDataUseCase
    {
        private readonly IEyeTrackerService _eyeTrackerService;
        private readonly IDataTransferService dataTransferService;
        private Action<GazeDataEventArgs> _gazeDataHandler;


        public CollectGazeDataUseCase(
            IEyeTrackerService eyeTrackerService,
            IDataTransferService dataTransferService)
        {
            _eyeTrackerService = eyeTrackerService;
            this.dataTransferService = dataTransferService;
        }

        public async Task<bool> StartAsync()
        {
            var eyetrackerStatus = await _eyeTrackerService.GetStatusAsync();

            if (eyetrackerStatus.IsConnected)
            {
                dataTransferService.ClearGazeData();

                // Create and store the delegate instance if it's not already created.
                if (_gazeDataHandler == null)
                {
                    _gazeDataHandler = gazeData => dataTransferService.AddGazeData(gazeData);
                }

                _eyeTrackerService.GazeDataCollected += _gazeDataHandler;
                _eyeTrackerService.StartDataCollection(eyetrackerStatus.Tracker);
                return true;
            }
            return false;
        }

        public async Task StopAsync()
        {
            var eyetrackerStatus = await _eyeTrackerService.GetStatusAsync();
            _eyeTrackerService.StopDataCollection();

            // Unsubscribe using the stored delegate instance.
            if (_gazeDataHandler != null)
            {
                _eyeTrackerService.GazeDataCollected -= _gazeDataHandler;
                _gazeDataHandler = null;
            }
        }

    }

}
