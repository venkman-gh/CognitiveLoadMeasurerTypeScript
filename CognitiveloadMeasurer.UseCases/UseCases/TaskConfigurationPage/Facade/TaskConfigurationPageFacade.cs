using CognitiveloadMeasurer.UseCases.UseCases.TaskConfigurationPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPage.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPage.Facade
{
    public class TaskConfigurationPageFacade : ITaskConfigurationPageFacade
    {
        private readonly IGetSelectedShapeImagesUseCase getSelectedShapeImagesUseCase;
        private readonly IGetExperimentUseCase getExperimentUseCase;
        private readonly ISaveOrUpdateTaskConfigurationUseCase saveOrUpdateTaskConfigurationUseCase;
        private readonly IGetTaskConfigurationUseCase getTaskConfigurationUseCase;
        private readonly IGetSolutionShapeImageUseCase getSolutionShapeImageUseCase;
        private readonly ISaveOrUpdateShapeImageUseCase saveOrUpdateShapeImageUseCase;
        private readonly IGetTaskConfigurationShapeImageAndDtosUseCase getTaskConfigurationShapeImageAndDtosUseCase;

        public TaskConfigurationPageFacade
            (
            IGetSelectedShapeImagesUseCase getSelectedShapeImagesUseCase,
            IGetExperimentUseCase getExperimentUseCase, 
            ISaveOrUpdateTaskConfigurationUseCase saveOrUpdateTaskConfigurationUseCase,
            IGetTaskConfigurationUseCase getTaskConfigurationUseCase,
            IGetSolutionShapeImageUseCase getSolutionShapeImageUseCase,
            ISaveOrUpdateShapeImageUseCase saveOrUpdateShapeImageUseCase,
            IGetTaskConfigurationShapeImageAndDtosUseCase getTaskConfigurationShapeImageAndDtosUseCase
            )
        {
            this.getSelectedShapeImagesUseCase=getSelectedShapeImagesUseCase;
            this.getExperimentUseCase=getExperimentUseCase;
            this.saveOrUpdateTaskConfigurationUseCase=saveOrUpdateTaskConfigurationUseCase;
            this.getTaskConfigurationUseCase=getTaskConfigurationUseCase;
            this.getSolutionShapeImageUseCase=getSolutionShapeImageUseCase;
            this.saveOrUpdateShapeImageUseCase=saveOrUpdateShapeImageUseCase;
            this.getTaskConfigurationShapeImageAndDtosUseCase=getTaskConfigurationShapeImageAndDtosUseCase;
        }

        public async Task<OperationResult<TaskConfigurationDto>> GetTaskConfigurationDtoAsync(Guid taskConfigId)
        {
            return await getTaskConfigurationUseCase.ExecuteAsync(taskConfigId);
        }

        public async Task<OperationResult<ExperimentDto>> GetExperimentDtoAsync(Guid experimentId)
        {
            return await getExperimentUseCase.ExecuteAsync(experimentId);
        }

        public async Task<OperationResult<List<ShapeImageDto>>> GetSelectedShapeImageDtosAsync(List<Guid> shapeImageDtoId)
        {
            return await getSelectedShapeImagesUseCase.ExecuteAsync(shapeImageDtoId);
        }

        public Task<OperationResult> SaveOrUpdateTaskConfigurationAsync(ExperimentDto expDto, Guid taskConfigId, string title, string description, string hexBackgroundColor, int rows, int columns, ICollection<TaskConfigurationShapeImageDto> taskConfigurationShapeImageDtos, Guid solutionShapeImageId, bool enableAnimation, List<MunznerRanking> selectedMunznerRankings)
        {
            return saveOrUpdateTaskConfigurationUseCase.ExecuteAsync(expDto, taskConfigId, title, description, hexBackgroundColor, rows, columns, taskConfigurationShapeImageDtos, solutionShapeImageId, enableAnimation, selectedMunznerRankings); 
        }

        //public List<TaskConfigurationShapeImage> CreateTaskConfigurationShapeImages(Guid taskConfigurationId, List<ShapeImageDto> selectedShapeImageDtos)
        //{
        //    return createTaskConfigurationShapeImagesUseCase.Execute(taskConfigurationId, selectedShapeImageDtos);
        //}

        public async Task<OperationResult<ShapeImageDto>> GetSolutionShapeImageDtoAsync(Guid shapeImageDtoId)
        {
            return await getSolutionShapeImageUseCase.ExecuteAsync(shapeImageDtoId);
        }


        public async Task<OperationResult> UpdateShapeImageAsync(ShapeImageDto shapeImageDto)
        {
            return await saveOrUpdateShapeImageUseCase.UpdateShapeImageAsync(shapeImageDto);
        }

        public OperationResult<List<TaskConfigurationShapeImageDto>> GetTaskConfigurationShapeImageDtos(Guid taskId, List<ShapeImageDto> shapeImageDtos, double defaultRotationSpeed = 0, bool defaultRotateClockwise = true, bool defaultUseOrbit = false)
        {
            return getTaskConfigurationShapeImageAndDtosUseCase.ExecuteDto(taskId, shapeImageDtos, defaultRotationSpeed, defaultRotateClockwise ,  defaultUseOrbit );
        }

        public OperationResult<List<TaskConfigurationShapeImage>> GetTaskConfigurationShapeImages(Guid taskId, List<ShapeImageDto> shapeImageDtos, double defaultRotationSpeed = 0, bool defaultRotateClockwise = true, bool defaultUseOrbit = false)
        {
            return getTaskConfigurationShapeImageAndDtosUseCase.ExecuteList(taskId, shapeImageDtos, defaultRotationSpeed, defaultRotateClockwise, defaultUseOrbit);
        }

        public async Task<OperationResult<TaskConfigurationShapeImage>> GetTaskConfigurationShapeImageAsync(Guid taskId, Guid shapeImageId, double defaultRotationSpeed = 0, bool defaultRotateClockwise = true, bool defaultUseOrbit = false)
        {
            return await getTaskConfigurationShapeImageAndDtosUseCase.ExecuteAsyncSingle(taskId, shapeImageId, defaultRotationSpeed, defaultRotateClockwise, defaultUseOrbit);
        }

        public async Task<OperationResult<TaskConfigurationShapeImageDto>> GetTaskConfigurationShapeImageDtoAsync(Guid taskId, Guid shapeImageId, double defaultRotationSpeed = 0, bool defaultRotateClockwise = true, bool defaultUseOrbit = false)
        {
            return await getTaskConfigurationShapeImageAndDtosUseCase.ExecuteAsyncSingleDto(taskId, shapeImageId, defaultRotationSpeed, defaultRotateClockwise, defaultUseOrbit);
        }
    }
}
