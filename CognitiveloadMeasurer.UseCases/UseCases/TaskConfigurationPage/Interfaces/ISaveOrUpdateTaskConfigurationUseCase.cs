using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPage.Interfaces
{
    public interface ISaveOrUpdateTaskConfigurationUseCase
    {
        Task<OperationResult> ExecuteAsync(ExperimentDto expDto, Guid taskConfigId, string title, string description, string hexBackgroundColor, int rows, int columns, ICollection<TaskConfigurationShapeImageDto> taskConfigurationShapeImageDtos, Guid solutionShapeImageId, bool enableAnimation, List<MunznerRanking> selectedMunznerRankings);
        Task<OperationResult> UpdateTaskConfigurationAsync(TaskConfigurationDto taskConfigurationDto);
        Task<OperationResult> SaveTaskConfigurationAsync(ExperimentDto expDto, TaskConfigurationDto taskConfigurationDto);
    }
}