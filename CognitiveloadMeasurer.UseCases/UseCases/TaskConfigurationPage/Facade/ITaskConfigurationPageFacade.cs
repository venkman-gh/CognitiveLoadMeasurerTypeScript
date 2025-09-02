using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPage.Facade
{
    public interface ITaskConfigurationPageFacade
    {
        /// </summary>
        Task<OperationResult<TaskConfigurationDto>> GetTaskConfigurationDtoAsync(Guid taskConfigId);
        Task<OperationResult<ExperimentDto>> GetExperimentDtoAsync(Guid experimentId);
        Task<OperationResult<List<ShapeImageDto>>> GetSelectedShapeImageDtosAsync(List<Guid> shapeImageDtoId);
        Task<OperationResult<ShapeImageDto>> GetSolutionShapeImageDtoAsync(Guid shapeImageDtoId);
        Task<OperationResult> SaveOrUpdateTaskConfigurationAsync(ExperimentDto expDto, Guid taskConfigId, string title, string description, string hexBackgroundColor, int rows, int columns, ICollection<TaskConfigurationShapeImageDto> taskConfigurationShapeImageDtos, Guid solutionShapeImageId, bool enableAnimation, List<MunznerRanking> selectedMuznerRankings);
        Task<OperationResult> UpdateShapeImageAsync(ShapeImageDto shapeImageDto);
        OperationResult<List<TaskConfigurationShapeImageDto>> GetTaskConfigurationShapeImageDtos(Guid taskId, List<ShapeImageDto> shapeImageDtos, double defaultRotationSpeed = 0, bool defaultRotateClockwise = true, bool defaultUseOrbit = false);
        OperationResult<List<TaskConfigurationShapeImage>> GetTaskConfigurationShapeImages(Guid taskId, List<ShapeImageDto> shapeImageDtos, double defaultRotationSpeed = 0, bool defaultRotateClockwise = true, bool defaultUseOrbit = false);
        Task<OperationResult<TaskConfigurationShapeImage>> GetTaskConfigurationShapeImageAsync(Guid taskId, Guid shapeImageId, double defaultRotationSpeed = 0, bool defaultRotateClockwise = true, bool defaultUseOrbit = false);
        Task<OperationResult<TaskConfigurationShapeImageDto>> GetTaskConfigurationShapeImageDtoAsync(Guid taskId, Guid shapeImageId, double defaultRotationSpeed = 0, bool defaultRotateClockwise = true, bool defaultUseOrbit = false);

    }
}

