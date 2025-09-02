using CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.Shared
{
    public class GetParticipantUseCase: IGetParticipantUseCase
    {
        private readonly IParticipantRepository participantRepository;

        public GetParticipantUseCase(IParticipantRepository participantRepository)
        {
            this.participantRepository=participantRepository;
        }

        public async Task<OperationResult<ParticipantDto>> ExecuteAsync(Guid pId)
        {
            return await participantRepository.GetParticipantByIdAsync(pId);
        }
    }
}
