using CognitiveloadMeasurer.UseCases.UseCases.ExperimentDetailPage;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentDetailPage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.ParticipantWelcomePage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.ParticipantWelcomePage.Facade
{
    public class ParticipantWelcomePageFacade: IParticipantWelcomePageFacade
    {
        private readonly ICollectGazeDataUseCase collectGazeDataUseCase;
        private readonly IStartEmotivSessionUseCase startEmotivSessionUseCase;
        private readonly IGetExperimentUseCase getExperimentUseCase;
        private readonly IGetParticipantUseCase getParticipantUseCase;
        private readonly IGetTasksInExperimentUseCase getTasksInExperimentUseCase;

        public ParticipantWelcomePageFacade(
            ICollectGazeDataUseCase collectGazeDataUseCase, 
            IStartEmotivSessionUseCase startEmotivSessionUseCase,
            IGetExperimentUseCase getExperimentUseCase,
            IGetParticipantUseCase getParticipantUseCase,
            IGetTasksInExperimentUseCase getTasksInExperimentUseCase
            )
        {
            this.collectGazeDataUseCase=collectGazeDataUseCase;
            this.startEmotivSessionUseCase=startEmotivSessionUseCase;
            this.getExperimentUseCase=getExperimentUseCase;
            this.getParticipantUseCase=getParticipantUseCase;
            this.getTasksInExperimentUseCase=getTasksInExperimentUseCase;
        }

        public async Task<bool> StartEmotivSessionAsync(IEnumerable<EmotivStreamOption> selectedStreams)
        {
            return await startEmotivSessionUseCase.ExecuteAsync(selectedStreams);
        }

        public async Task<bool> StartCollectingGazeDataAsync()
        {
           return  await collectGazeDataUseCase.StartAsync();
        }

        public async Task StopCollectingGazeDataAsync()
        {
            await collectGazeDataUseCase.StopAsync();
        }

        public async Task<OperationResult<ExperimentDto>> GetExperimentDtoAsync(Guid expId)
        {
            return await getExperimentUseCase.ExecuteAsync(expId);
        }

        public async Task<OperationResult<List<ExperimentTaskDto>>> GetTasksInExperimentAsync(Guid expId, bool includeTaskConfiguration)
        {
            return await getTasksInExperimentUseCase.ExecuteAsync(expId, includeTaskConfiguration);
        }


        public async Task<OperationResult<ParticipantDto>> GetParticipantDtoasync(Guid pId)
        {
            return await getParticipantUseCase.ExecuteAsync(pId);
        }
    }
}
