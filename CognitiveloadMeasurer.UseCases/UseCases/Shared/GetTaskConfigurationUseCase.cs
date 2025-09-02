using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.Shared
{

    public class GetTaskConfigurationUseCase : IGetTaskConfigurationUseCase
    {
            private readonly ITaskConfigurationRepository taskConfigurationRepository;


            public GetTaskConfigurationUseCase( ITaskConfigurationRepository taskConfigurationRepository)
            {
                this.taskConfigurationRepository = taskConfigurationRepository;

            }

            public async Task<OperationResult<TaskConfigurationDto>> ExecuteAsync(Guid taskId)
            {
                return await taskConfigurationRepository.GetTaskConfigurationAsync(taskId);

            }

    }

    }
