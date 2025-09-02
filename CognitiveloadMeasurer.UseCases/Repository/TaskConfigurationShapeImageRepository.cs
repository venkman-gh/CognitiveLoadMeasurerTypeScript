using CognitiveLoadMeasurer.Domain.Factories.Interfaces;
using CognitiveLoadMeasurer.Domain.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CognitiveLoadMeasurer.UseCases.Repository
{
    public class TaskConfigurationShapeImageRepository : ITaskConfigurationShapeImageRepository
    {
        private readonly IRepository<TaskConfigurationShapeImage> repository;
        private readonly ITaskConfigurationShapeImageFactory taskConfigurationShapeImageFactory;
        private readonly IShapeImageRepository shapeImageRepository;

        public TaskConfigurationShapeImageRepository(
            IRepository<TaskConfigurationShapeImage> repository,
            ITaskConfigurationShapeImageFactory taskConfigurationShapeImageFactory,
            IShapeImageRepository shapeImageRepository
        )
        {
            this.repository = repository;
            this.taskConfigurationShapeImageFactory = taskConfigurationShapeImageFactory;
            this.shapeImageRepository = shapeImageRepository;
        }

        public async Task<OperationResult<List<TaskConfigurationShapeImage>>> GetAllAsync()
        {
            try
            {
                var result = await repository.GetAll()
                    .Include(x => x.TaskConfiguration)
                    .Include(x => x.ShapeImage)
                    .AsNoTracking()
                    .ToListAsync();

                return OperationResult<List<TaskConfigurationShapeImage>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return OperationResult<List<TaskConfigurationShapeImage>>.FailureResult("An error occurred while retrieving TaskConfigurationShapeImages: " + ex.Message);
            }
        }

        public async Task<OperationResult<TaskConfigurationShapeImage?>> GetByIdAsync(Guid id)
        {
            try
            {
                var result = await repository.GetAll()
                    .Include(x => x.TaskConfiguration)
                    .Include(x => x.ShapeImage)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);

                return OperationResult<TaskConfigurationShapeImage?>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return OperationResult<TaskConfigurationShapeImage?>.FailureResult($"An error occurred while retrieving the TaskConfigurationShapeImage with ID {id}: " + ex.Message);
            }
        }

        private async Task<TaskConfigurationShapeImage> MapToDomain(TaskConfigurationShapeImageDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var shapeImage = await shapeImageRepository.GetByIdAsync(dto.ShapeImageDtoId);
            if (shapeImage == null)
                throw new KeyNotFoundException($"ShapeImage with ID {dto.ShapeImageDtoId} not found.");

            return taskConfigurationShapeImageFactory.Create(
                dto.TaskConfigurationDtoId,
                dto.ShapeImageDtoId,
                dto.RotationSpeed,
                dto.RotateClockwise,
                dto.UseOrbit
            );
        }

        public async Task<OperationResult<TaskConfigurationShapeImage>> SaveAsync(TaskConfigurationShapeImageDto dto)
        {
            if (dto == null)
                return OperationResult<TaskConfigurationShapeImage>.FailureResult("TaskConfigurationShapeImage DTO cannot be null.");

            try
            {
                var entity = await MapToDomain(dto);
                var saved = await repository.CreateAsync(entity);
                return OperationResult<TaskConfigurationShapeImage>.SuccessResult(saved);
            }
            catch (Exception ex)
            {
                return OperationResult<TaskConfigurationShapeImage>.FailureResult("An error occurred while saving the TaskConfigurationShapeImage: " + ex.Message);
            }
        }

        public async Task<OperationResult> UpdateAsync(TaskConfigurationShapeImageDto dto)
        {
            if (dto == null)
                return OperationResult.FailureResult("DTO cannot be null.");

            try
            {
                var existingEntity = await repository.GetSingleAsync(dto.TaskConfigurationShapeImageDtoId);
                if (existingEntity == null)
                    return OperationResult.FailureResult($"TaskConfigurationShapeImage with ID {dto.TaskConfigurationShapeImageDtoId} was not found.");

                existingEntity.TaskConfigurationId = dto.TaskConfigurationDtoId;
                existingEntity.ShapeImageId = dto.ShapeImageDtoId;
                existingEntity.RotationSpeed = dto.RotationSpeed;
                existingEntity.RotateClockwise = dto.RotateClockwise;
                existingEntity.UseOrbit = dto.UseOrbit;

                var success = await repository.UpdateAsync(existingEntity);
                return success
                    ? OperationResult.SuccessResult()
                    : OperationResult.FailureResult("Update failed.");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult("An error occurred while updating the TaskConfigurationShapeImage: " + ex.Message);
            }
        }

        public async Task<OperationResult> DeleteAsync(Guid id)
        {
            try
            {
                var existingEntity = await repository.GetSingleAsync(id);
                if (existingEntity == null)
                    return OperationResult.FailureResult($"TaskConfigurationShapeImage with ID {id} was not found.");

                var success = await repository.DeleteAsync(existingEntity);
                return success
                    ? OperationResult.SuccessResult()
                    : OperationResult.FailureResult("Delete failed.");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult("An error occurred while deleting the TaskConfigurationShapeImage: " + ex.Message);
            }
        }
    }

}
