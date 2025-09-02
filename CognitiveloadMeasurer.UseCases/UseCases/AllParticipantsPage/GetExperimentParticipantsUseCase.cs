using CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage
{
    public class GetExperimentParticipantsUseCase: IGetExperimentParticipantsUseCase
    {
        private readonly IParticipantRepository participantRepository;

        public GetExperimentParticipantsUseCase(IParticipantRepository participantRepository)
        {
            this.participantRepository=participantRepository;
        }

        public async Task<OperationResult<List<ParticipantDto>>> ExecuteAsync(ExperimentDto experimentDto)
        {
            return await participantRepository.GetAllParticipantsByExperimentAsync(experimentDto);
        }
    }

}

