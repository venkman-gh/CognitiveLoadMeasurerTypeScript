using CognitiveloadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveloadMeasurer.UseCases.Models.Dtos;
using CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.Shared
{
    public class GetResultsDataForExperimentUseCase: IGetResultsDataForExperimentUseCase
    {
        private readonly IParticipantTaskRepository participantTaskRepository;
        private readonly IParticipantRepository participantRepository;
        private readonly ITaskConfigurationRepository taskConfigurationRepository;
        private readonly IParticipantTaskFlatExportDtoFactory participantTaskFlatExportDtoFactory;
        private readonly IExperimentRepository experimentRepository;

        public GetResultsDataForExperimentUseCase(
            IParticipantTaskRepository participantTaskRepository,
            IParticipantRepository participantRepository,
            ITaskConfigurationRepository taskConfigurationRepository,
            IParticipantTaskFlatExportDtoFactory participantTaskFlatExportDtoFactory,
            IExperimentRepository experimentRepository

            )
        {
            this.participantTaskRepository=participantTaskRepository;
            this.participantRepository=participantRepository;
            this.taskConfigurationRepository=taskConfigurationRepository;
            this.participantTaskFlatExportDtoFactory=participantTaskFlatExportDtoFactory;
            this.experimentRepository=experimentRepository;
        }


        public async Task<OperationResult<List<ParticipantTaskFlatExportDto>>> ExecuteAsync(Guid expId)
        {
            try
            {
                var expDto = await experimentRepository.GetExperimentWithExperimentTasksAsync(expId);
                var tasks = await participantTaskRepository.GetByExperimentIdAsync(expId);
                var participantIds = tasks.Data.Select(t => t.ParticipantDtoId).Distinct().ToList();
                var taskConfigIds = tasks.Data.Select(t => t.TaskConfigurationDtoId).Distinct().ToList();

                // Fetch participant names
                var participantsResult = await participantRepository.GetByIdsAsync(participantIds);
                if (!participantsResult.Success)
                    return OperationResult<List<ParticipantTaskFlatExportDto>>.FailureResult(participantsResult.Message);

                var participants = participantsResult.Data.ToDictionary(p => p.ParticipantDtoId, p => p.Name);

                // Fetch task configuration metadata
                var taskConfigsResult = await taskConfigurationRepository.GetByIdsAsync(taskConfigIds);
                if (!taskConfigsResult.Success)
                    return OperationResult<List<ParticipantTaskFlatExportDto>>.FailureResult(taskConfigsResult.Message);

                var taskConfigs = taskConfigsResult.Data.ToDictionary(tc => tc.TaskConfigurationDtoId, tc => tc);

                // Flatten
                var flatDtos = tasks.Data.Select(t =>
                {
                    var participantName = participants.TryGetValue(t.ParticipantDtoId, out var name) ? name : "Unknown";
                    var taskConfig = taskConfigs.TryGetValue(t.TaskConfigurationDtoId, out var config) ? config : null;

                    return participantTaskFlatExportDtoFactory.Create(t.ParticipantDtoId, participantName, t, taskConfig, expDto.Data);
                }).ToList();

                return OperationResult<List<ParticipantTaskFlatExportDto>>.SuccessResult(flatDtos);
            }
            catch (Exception ex)
            {
                return OperationResult<List<ParticipantTaskFlatExportDto>>.FailureResult($"Error creating export: {ex.Message}");
            }
        }





    }
}
