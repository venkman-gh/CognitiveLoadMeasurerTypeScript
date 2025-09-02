using CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared;

namespace CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage.Facade
{
    public class AllParticipantsPageFacade: IAllParticipantsPageFacade
    {
        private readonly IGetExperimentUseCase getExperimentUseCase;
        private readonly IParticipantDtoFactory participantDtoFactory;
        private readonly IGetExperimentParticipantsUseCase getExperimentParticipantsUseCase;
        private readonly ISaveNewParticipantUseCase saveNewParticipantUseCase;
        private readonly IDataTransferService dataTransferService;
        private readonly IDeleteParticipantUseCase deleteParticipantUseCase;
        private readonly IRemoveParticipantTaskResultsUseCase removeParticipantTaskResultsUseCase;

        public AllParticipantsPageFacade(
            IGetExperimentUseCase getExperimentUseCase,
            IParticipantDtoFactory participantDtoFactory,
            IGetExperimentParticipantsUseCase getExperimentParticipantsUseCase,
            ISaveNewParticipantUseCase saveNewParticipantUseCase,
            IDataTransferService dataTransferService,
            IDeleteParticipantUseCase deleteParticipantUseCase,
            IRemoveParticipantTaskResultsUseCase removeParticipantTaskResultsUseCase
            )
        {
            this.getExperimentUseCase=getExperimentUseCase;
            this.participantDtoFactory=participantDtoFactory;
            this.getExperimentParticipantsUseCase=getExperimentParticipantsUseCase;
            this.saveNewParticipantUseCase=saveNewParticipantUseCase;
            this.dataTransferService=dataTransferService;
            this.deleteParticipantUseCase=deleteParticipantUseCase;
            this.removeParticipantTaskResultsUseCase=removeParticipantTaskResultsUseCase;
        }


        public async Task<OperationResult<ExperimentDto>> GetExperimentAsync(Guid expId)
        {
            return await getExperimentUseCase.ExecuteAsync(expId);
        }

        public ParticipantDto CreateNewParticipant()
        {
            return participantDtoFactory.Create(Guid.Empty, string.Empty);
        }

        public async Task<OperationResult<List<ParticipantDto>>> GetExperimentParticipants(ExperimentDto experimentDto)
        {
            return await getExperimentParticipantsUseCase.ExecuteAsync(experimentDto);
        }

        public async Task<OperationResult> SaveNewParticipantAsync(string participantName, ExperimentDto expDto)
        {
            return await saveNewParticipantUseCase.ExecuteAsync(participantName, expDto);
        }

        public void SetParticipantFolderName(string name)
        {
            dataTransferService.DirPart = name; 
        }

        public async Task<OperationResult> DeleteParticipantAsync(ExperimentDto experimentDto, Guid participantId)
        {
            return await deleteParticipantUseCase.ExecuteAsync(experimentDto, participantId);
        }

        public async Task<OperationResult<List<Guid>>> RemoveParticipantTaskResultsAsync(ExperimentDto expDto, Guid pId)
        {
            return await removeParticipantTaskResultsUseCase.ExecuteAsync(expDto, pId);
        }

        public async Task<bool> HasParticipantTaskResultsAsync(ExperimentDto expDto, Guid pId)
        {
            return await removeParticipantTaskResultsUseCase.HasParticipantTaskResultsAsync(expDto, pId);
        }


    }
}
