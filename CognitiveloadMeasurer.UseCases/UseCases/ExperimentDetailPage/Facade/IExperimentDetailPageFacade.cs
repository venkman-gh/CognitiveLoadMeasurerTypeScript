using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.UseCases.ExperimentDetailPage.Facade
{
    public interface IExperimentDetailPageFacade
    {
        Task<OperationResult<ExperimentDto>> GetExperimentDtoAsync(Guid expId);
        Task<OperationResult<List<ExperimentTaskDto>>> GetTasksInExperimentAsync(Guid expId, bool includeTaskConfiguration);
        Task<OperationResult<ResearcherDto>> GetResearcherDtoAsync(Guid id);
        Task<OperationResult<TaskConfigurationDto>> GetTaskConfigurationAsync(Guid id);
        void SetExperimentTitleForFolder(string title);
        Task<OperationResult> UpdateExperimentAsync(ExperimentDto expDto);
        Task<OperationResult> DeleteTaskConfigurationAsync(Guid taskId);
        Task<OperationResult> UpdateExperimentDtoAsync(ExperimentDto experimentDto);
        Task<OperationResult> SaveTaskConfigurationAsync(ExperimentDto expDto, TaskConfigurationDto taskConfigurationDto);
        Task<OperationResult> UpdateTaskConfigurationAsync(TaskConfigurationDto taskConfigurationDto);
        Task<OperationResult> AnyParticipantTaskResultsPresentAsync(Guid expId);
        Task<OperationResult<TaskConfigurationDto>> CloneTaskConfigurationAsync(TaskConfigurationDto tDto);
    }
}