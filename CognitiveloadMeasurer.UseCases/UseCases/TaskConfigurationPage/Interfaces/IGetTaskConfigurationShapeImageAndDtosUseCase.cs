using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.UseCases.TaskConfigurationPage.Interfaces
{
    public interface IGetTaskConfigurationShapeImageAndDtosUseCase
    {
        OperationResult<List<TaskConfigurationShapeImageDto>> ExecuteDto(Guid taskId, List<ShapeImageDto> shapeImageDtos, double defaultRotationSpeed = 0, bool defaultRotateClockwise = true, bool defaultUseOrbit = false);
        OperationResult<List<TaskConfigurationShapeImage>> ExecuteList(Guid taskId, List<ShapeImageDto> shapeImageDtos, double defaultRotationSpeed = 0, bool defaultRotateClockwise = true, bool defaultUseOrbit = false);
        Task<OperationResult<TaskConfigurationShapeImage>> ExecuteAsyncSingle(Guid taskId, Guid shapeImageDtoId, double defaultRotationSpeed = 0, bool defaultRotateClockwise = true, bool defaultUseOrbit = false);
        Task<OperationResult<TaskConfigurationShapeImageDto>> ExecuteAsyncSingleDto(Guid taskId, Guid shapeImageDtoId, double defaultRotationSpeed = 0, bool defaultRotateClockwise = true, bool defaultUseOrbit = false);
    }
}