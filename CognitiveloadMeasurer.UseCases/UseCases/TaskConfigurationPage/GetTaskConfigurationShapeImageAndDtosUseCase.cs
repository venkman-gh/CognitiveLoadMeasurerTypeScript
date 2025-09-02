using CognitiveloadMeasurer.UseCases.UseCases.TaskConfigurationPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Factories.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.TaskConfigurationPage
{
    public class GetTaskConfigurationShapeImageAndDtosUseCase: IGetTaskConfigurationShapeImageAndDtosUseCase
    {
        private readonly ITaskConfigurationShapeImageDtoFactory taskConfigurationShapeImageDtoFactory;
        private readonly ITaskConfigurationShapeImageFactory taskConfigurationShapeImageFactory;
        private readonly IShapeImageRepository shapeImageRepository;

        public GetTaskConfigurationShapeImageAndDtosUseCase(
            ITaskConfigurationShapeImageDtoFactory taskConfigurationShapeImageDtoFactory,
            ITaskConfigurationShapeImageFactory taskConfigurationShapeImageFactory,
            IShapeImageRepository shapeImageRepository
            )
        {
            this.taskConfigurationShapeImageDtoFactory=taskConfigurationShapeImageDtoFactory;
            this.taskConfigurationShapeImageFactory=taskConfigurationShapeImageFactory;
            this.shapeImageRepository=shapeImageRepository;
        }

        public OperationResult<List<TaskConfigurationShapeImageDto>> ExecuteDto(
            Guid taskId,
            List<ShapeImageDto> shapeImageDtos,
            double defaultRotationSpeed = 0,
            bool defaultRotateClockwise = true,
            bool defaultUseOrbit = false)
        {
            if (shapeImageDtos == null || shapeImageDtos.Count == 0)
                return OperationResult<List<TaskConfigurationShapeImageDto>>.SuccessResult(new List<TaskConfigurationShapeImageDto>()); // Return an empty list if no images.

            var result = shapeImageDtos.Select(si =>
                taskConfigurationShapeImageDtoFactory.Create(
                    taskId,
                    si, 
                    defaultRotationSpeed,
                    defaultRotateClockwise,
                    defaultUseOrbit, null)
            ).ToList();
            return OperationResult<List<TaskConfigurationShapeImageDto>>.SuccessResult(result);
        }


        public OperationResult<List<TaskConfigurationShapeImage>> ExecuteList(
            Guid taskId,
            List<ShapeImageDto> shapeImageDtos,
            double defaultRotationSpeed = 0,
            bool defaultRotateClockwise = true,
            bool defaultUseOrbit = false)
        {
            if (shapeImageDtos == null || shapeImageDtos.Count == 0)
                return OperationResult<List<TaskConfigurationShapeImage>>.SuccessResult( new List<TaskConfigurationShapeImage>()); 

            var result = shapeImageDtos.Select(si =>
                taskConfigurationShapeImageFactory.Create(
                    taskId,
                    si.ShapeImageDtoId,
                    defaultRotationSpeed,
                    defaultRotateClockwise,
                    defaultUseOrbit)
            ).ToList();
            return OperationResult<List<TaskConfigurationShapeImage>>.SuccessResult(result);
        }



        public async Task<OperationResult<TaskConfigurationShapeImage>> ExecuteAsyncSingle(Guid taskId, Guid shapeImageDtoId, double defaultRotationSpeed = 0, bool defaultRotateClockwise = true, bool defaultUseOrbit = false)
        {
            var si = await shapeImageRepository.GetByIdAsync(shapeImageDtoId);
            if (!si.Success)
                return OperationResult<TaskConfigurationShapeImage>.FailureResult(si.Message);

            var result = taskConfigurationShapeImageFactory.Create(taskId, shapeImageDtoId,  defaultRotationSpeed, defaultRotateClockwise, defaultUseOrbit);
            return OperationResult<TaskConfigurationShapeImage>.SuccessResult(result);
        }


        public async Task<OperationResult<TaskConfigurationShapeImageDto>> ExecuteAsyncSingleDto(Guid taskId, Guid shapeImageDtoId, double defaultRotationSpeed = 0, bool defaultRotateClockwise = true, bool defaultUseOrbit = false)
        {
            var siDto = await shapeImageRepository.GetShapeImageDtoAsync(shapeImageDtoId);
            if (!siDto.Success)
                return OperationResult<TaskConfigurationShapeImageDto>.FailureResult(siDto.Message);

            var result = taskConfigurationShapeImageDtoFactory.Create(taskId, siDto.Data, defaultRotationSpeed, defaultRotateClockwise, defaultUseOrbit, null);
            return OperationResult<TaskConfigurationShapeImageDto>.SuccessResult(result);
        }

    }
}
