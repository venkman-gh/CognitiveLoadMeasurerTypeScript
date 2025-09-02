using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.ParticipantTaskPage.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.ParticipantTaskPage
{
    public class LoadParticipantTaskDataUseCase : ILoadParticipantTaskDataUseCase
    {
        private readonly IExperimentRepository experimentRepository;
        private readonly IParticipantRepository participantRepository;
        private readonly ITaskConfigurationRepository taskConfigurationRepository;
        private readonly IDataTransferService _dataTransferService;

        public LoadParticipantTaskDataUseCase(
            IExperimentRepository experimentRepository,
            IParticipantRepository participantRepository,
            ITaskConfigurationRepository taskConfigurationRepository,
            IDataTransferService dataTransferService)
        {
            this.experimentRepository = experimentRepository;
            this.participantRepository = participantRepository;
            this.taskConfigurationRepository = taskConfigurationRepository;
            _dataTransferService = dataTransferService;
        }

        public async Task<OperationResult<ExperimentDto>> GetExperimentDtoAsync(Guid experimentId)
        {
            var expDto = await experimentRepository.GetExperimentWithExperimentTasksAsync(experimentId);
            if (!expDto.Success)
            {
                return OperationResult<ExperimentDto>.FailureResult(expDto.Message);
            }
            return expDto;
        }

        public async Task<OperationResult<TaskConfigurationDto>> GetTaskConfigurationDtoAsync(Guid taskId)
        {
            var taskConfig = await taskConfigurationRepository.GetTaskConfigurationAsync(taskId);
            if (!taskConfig.Success)
            {
                return OperationResult<TaskConfigurationDto>.FailureResult($"No Task found with id {taskId}");
            }
            return taskConfig;
        }

        public async Task<OperationResult<ParticipantDto>> GetParticipantAsync(Guid participantId)
        {

            var pDto = await participantRepository.GetParticipantByIdAsync(participantId);
            if (pDto == null)
            {
                throw new ArgumentException("Participant could not be found!");
            }
            _dataTransferService.DirPart = pDto.Data.Name;

            return pDto;
        }

    }
}
