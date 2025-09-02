using CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage
{
    public class DeleteParticipantUseCase: IDeleteParticipantUseCase
    {
        private readonly IFileDirectoryManager fileDirectoryManager;
        private readonly ILocalAppSettings localAppSettings;
        private readonly IDataTransferService dataTransferService;
        private readonly IParticipantRepository participantRepository;

        public DeleteParticipantUseCase(
            IFileDirectoryManager fileDirectoryManager,
            IDataTransferService dataTransferService,
            IParticipantRepository participantRepository,
            ILocalAppSettings localAppSettings
            )
        {
            this.fileDirectoryManager = fileDirectoryManager;
            this.dataTransferService = dataTransferService;
            this.participantRepository=participantRepository;
            this.localAppSettings = localAppSettings;
        }

        public async Task<OperationResult> ExecuteAsync(ExperimentDto experimentDto, Guid participantId)
        {
            var participantToRemove = experimentDto.ParticipantsInExperimentDto.FirstOrDefault(pe => pe.ParticipantDtoId == participantId);

            if (participantToRemove == null)
            {
                return OperationResult.FailureResult("Participant not found in experiment.");
            }

            experimentDto.ParticipantsInExperimentDto.Remove(participantToRemove);

            await participantRepository.DeleteAsync(participantToRemove.ParticipantDtoId);

            var folder = dataTransferService.GetParticipantFolderPath(localAppSettings.GetOutputFolder());
            var deleteResult = await fileDirectoryManager.DeleteFolderAsync(folder);

            if (!deleteResult.Success)
            {
                return OperationResult.FailureResult(deleteResult.Message);
            }

            return OperationResult.SuccessResult("Participant deleted successfully.");
        }
    }

}
