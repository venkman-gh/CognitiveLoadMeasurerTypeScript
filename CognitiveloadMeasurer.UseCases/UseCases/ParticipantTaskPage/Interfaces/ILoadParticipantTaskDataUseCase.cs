using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.UseCases.ParticipantTaskPage.Interfaces
{
    public interface ILoadParticipantTaskDataUseCase
    {
        Task<OperationResult<ExperimentDto>> GetExperimentDtoAsync(Guid experimentId);
        Task<OperationResult<TaskConfigurationDto>> GetTaskConfigurationDtoAsync(Guid taskId);
        Task<OperationResult<ParticipantDto>> GetParticipantAsync(Guid participantId);
     //   Task<bool> SetAppSizeAsync(Guid experimentId);
    }
}