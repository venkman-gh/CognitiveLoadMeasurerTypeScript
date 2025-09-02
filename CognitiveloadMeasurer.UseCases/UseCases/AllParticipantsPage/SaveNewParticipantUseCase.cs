using CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage
{
    public class SaveNewParticipantUseCase: ISaveNewParticipantUseCase
    {
        private readonly IFileDirectoryManager fileDirectoryManager;
        private readonly IParticipantDtoFactory participantDtoFactory;
        private readonly IParticipantExperimentDtoFactory participantExperimentDtoFactory;
        private readonly IParticipantRepository participantRepository;
        private readonly IExperimentRepository experimentRepository;
        private readonly IParticipantExperimentRepository participantExperimentRepository;
        private readonly IDataTransferService dataTransferService;
        private readonly ILocalAppSettings localAppSettings;

        public SaveNewParticipantUseCase
            (
            IParticipantRepository participantRepository,
            IExperimentRepository experimentRepository,
            IParticipantExperimentRepository participantExperimentRepository,
            IDataTransferService dataTransferService,
            ILocalAppSettings localAppSettings,
            IParticipantDtoFactory participantDtoFactory,
            IParticipantExperimentDtoFactory participantExperimentDtoFactory, 
            IFileDirectoryManager fileDirectoryManager
            )
        {
            this.participantRepository=participantRepository;
            this.experimentRepository=experimentRepository;
            this.participantExperimentRepository=participantExperimentRepository;
            this.dataTransferService=dataTransferService;
            this.localAppSettings=localAppSettings;
            this.participantDtoFactory=participantDtoFactory;
            this.participantExperimentDtoFactory=participantExperimentDtoFactory;
            this.fileDirectoryManager=fileDirectoryManager;
        }

        public async Task<OperationResult> ExecuteAsync(string participantName, ExperimentDto expDto)
        {
            if (!StringValidator.IsValidString(participantName))
            {
                return OperationResult.FailureResult("Please enter a valid name.");
            }

            var existingParticipants = await participantRepository.GetAllParticipantsByExperimentAsync(expDto);
            if (existingParticipants.Success)
            {
                if (existingParticipants.Data.Any(p => p.Name.Equals(participantName, StringComparison.OrdinalIgnoreCase)))
                {
                    return OperationResult.FailureResult("Participant name already exists.");
                }
            }

            var newParticipant = participantDtoFactory.Create(Guid.NewGuid(), participantName);
            var resultP = await participantRepository.SaveAsync(newParticipant);

            var experimentEntity = await experimentRepository.GetByIdBasicAsync(expDto.ExperimentId);
            if (!experimentEntity.Success)
            {
                return OperationResult.FailureResult("Experiment not found.");
            }

            var peDto = participantExperimentDtoFactory.Create(Guid.NewGuid(), resultP.Data.Id, expDto.ExperimentId, new List<ParticipantTask>());
            var partExpResult = await participantExperimentRepository.SaveAsync(peDto);
            if (!partExpResult.Success)
            {
                return OperationResult.FailureResult($"Failed to save ParticipantExperiment with id {peDto}.");

            }
            var createFolderResult = CreateFolderOnDisk(participantName);
            if (!createFolderResult.Success)
                return OperationResult.FailureResult(createFolderResult.Message);

            return OperationResult.SuccessResult();
        }

        private OperationResult CreateFolderOnDisk(string participantName)
        {
            dataTransferService.DirPart = participantName;
            var folder = dataTransferService.GetParticipantFolderPath(localAppSettings.GetOutputFolder());
            var dirResult = fileDirectoryManager.EnsureDirectoryCreated(folder);
            if (!dirResult.Success)
            {
                return OperationResult.FailureResult(dirResult.Message);
            }
            return OperationResult.SuccessResult();
        }
    }

}
