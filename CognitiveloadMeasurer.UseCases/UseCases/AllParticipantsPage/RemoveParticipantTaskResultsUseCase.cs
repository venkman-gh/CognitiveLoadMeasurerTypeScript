using CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using System.Collections.Generic;

namespace CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage
{
    public class RemoveParticipantTaskResultsUseCase : IRemoveParticipantTaskResultsUseCase
    {
        private readonly IParticipantTaskRepository participantTaskRepository;
        private readonly ITaskConfigurationRepository taskConfigurationRepository;
        private readonly IDataTransferService dataTransferService;
        private readonly ILocalAppSettings localAppSettings;
        private readonly IFileDirectoryManager fileDirectoryManager;
        private readonly IParticipantExperimentRepository participantExperimentRepository;

        public RemoveParticipantTaskResultsUseCase(
            IParticipantTaskRepository participantTaskRepository,
            ITaskConfigurationRepository taskConfigurationRepository,
            IDataTransferService dataTransferService,
            ILocalAppSettings localAppSettings,
            IFileDirectoryManager fileDirectoryManager,
            IParticipantExperimentRepository participantExperimentRepository
            )
        {
            this.participantTaskRepository=participantTaskRepository;
            this.taskConfigurationRepository=taskConfigurationRepository;
            this.dataTransferService=dataTransferService;
            this.localAppSettings=localAppSettings;
            this.fileDirectoryManager=fileDirectoryManager;
            this.participantExperimentRepository=participantExperimentRepository;
        }

        public async Task<bool> HasParticipantTaskResultsAsync(ExperimentDto experimentDto, Guid participantId)
        {
            var pExpDto = experimentDto.ParticipantsInExperimentDto.FirstOrDefault(pe => pe.ParticipantDtoId == participantId);
            var pExp = await participantExperimentRepository.GetByIdWithCoreRelationsAsync(pExpDto.ParticipantExperimentDtoId);
            if (!pExp.Success)
                return false;

            return pExp.Data.ParticipantTasks.Any();
        }


        public async Task<OperationResult<List<Guid>>> ExecuteAsync(ExperimentDto experimentDto, Guid participantId)
        {
            var peDto = experimentDto.ParticipantsInExperimentDto.FirstOrDefault(pe => pe.ParticipantDtoId == participantId);
            var pExpDto = participantExperimentRepository.GetParticipantExperimentWithCoreRelationsAsync(peDto.ParticipantExperimentDtoId).Result;
            if (!pExpDto.Success)
                return OperationResult<List<Guid>>.FailureResult("Participant not found in experiment.");

            if (!pExpDto.Data.ParticipantTasksDto.Any())
                return OperationResult<List<Guid>>.SuccessResult(new List<Guid>(), "No previous task results to remove.");

            var toInvalidate = new List<Guid>();
            var errorMessages = new List<string>();

            foreach (var pTaskDto in pExpDto.Data.ParticipantTasksDto.Where(x => x.ParticipantDtoId == participantId))
            {
                var deleteResult = await participantTaskRepository.DeleteAsync(pTaskDto.ParticipantTaskDtoId);
                if (!deleteResult.Success)
                    errorMessages.Add(deleteResult.Message);

                var taskConfig = await taskConfigurationRepository.GetTaskConfigurationAsync(pTaskDto.TaskConfigurationDtoId);
                var folder = dataTransferService.GetParticipantTaskFolderPath(localAppSettings.GetOutputFolder(), taskConfig.Data.Nr);

                var folderResult = await fileDirectoryManager.DeleteFolderAsync(folder);
                if (!folderResult.Success)
                    errorMessages.Add(folderResult.Message);

                toInvalidate.Add(pTaskDto.TaskConfigurationDtoId);
            }

            if (errorMessages.Any())
            {
                var combinedMessage = string.Join(Environment.NewLine, errorMessages);
                return OperationResult<List<Guid>>.FailureResult($"Some task results could not be deleted:\n{combinedMessage}");
            }

            return OperationResult<List<Guid>>.SuccessResult(toInvalidate, "All participant task results deleted successfully.");
        }

      
    }
}
