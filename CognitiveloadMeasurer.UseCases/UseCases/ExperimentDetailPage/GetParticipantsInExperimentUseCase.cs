using CognitiveloadMeasurer.UseCases.UseCases.ExperimentDetailPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentDetailPage
{
    public class GetParticipantsInExperimentUseCase: IGetParticipantsInExperimentUseCase
    {
        private readonly IParticipantExperimentRepository participantExperimentRepository;

        public GetParticipantsInExperimentUseCase(IParticipantExperimentRepository participantExperimentRepository)
        {
            this.participantExperimentRepository=participantExperimentRepository;
        }

        public async Task<OperationResult<List<ParticipantExperiment>>> ExecuteAsync(Guid expId)
        {
            return await participantExperimentRepository.GetByExperimentIdAsync(expId);         
        }

    }
}
