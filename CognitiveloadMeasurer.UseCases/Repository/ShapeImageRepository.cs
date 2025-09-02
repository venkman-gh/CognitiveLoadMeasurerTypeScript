using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.Domain.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CognitiveLoadMeasurer.UseCases.Repository
{
    public class ShapeImageRepository : IShapeImageRepository
    {
        private readonly IRepository<ShapeImage> repository;
        private readonly IShapeImageFactory shapeImageFactory;
        private readonly IShapeImageDtoFactory shapeImageDtoFactory;

        public ShapeImageRepository(IRepository<ShapeImage> repository, IShapeImageFactory shapeImageFactory, IShapeImageDtoFactory shapeImageDtoFactory)
        {
            this.repository = repository;
            this.shapeImageFactory = shapeImageFactory;
            this.shapeImageDtoFactory = shapeImageDtoFactory;
        }

        public async Task<OperationResult<List<ShapeImage>>> GetAllAsync()
        {
            try
            {
                var result = await repository.GetAll()
                    .AsNoTracking()
                    .ToListAsync();
                return OperationResult<List<ShapeImage>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return OperationResult<List<ShapeImage>>.FailureResult($"An error occurred while retrieving shape images: {ex.Message}");
            }
        }

        public async Task<OperationResult<ShapeImage?>> GetByIdAsync(Guid id)
        {
            try
            {
                var shapeImage = await repository.GetAll()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);

                return OperationResult<ShapeImage?>.SuccessResult(shapeImage);
            }
            catch (Exception ex)
            {
                return OperationResult<ShapeImage?>.FailureResult($"Error fetching shape image: {ex.Message}");
            }
        }

        public async Task<OperationResult<ShapeImageDto>> GetShapeImageDtoAsync(Guid id)
        {
            var result = await GetByIdAsync(id);
            if (!result.Success || result.Data == null)
            {
                return OperationResult<ShapeImageDto>.FailureResult($"ShapeImage with ID {id} was not found.");
            }

            var dto = shapeImageDtoFactory.Create(result.Data.Id, result.Data.FileName, result.Data.Data, result.Data.FileExtension);
            return OperationResult<ShapeImageDto>.SuccessResult(dto);
        }

        public async Task<OperationResult<ShapeImage>> SaveAsync(ShapeImageDto dto)
        {
            if (dto == null)
            {
                return OperationResult<ShapeImage>.FailureResult("DTO cannot be null.");
            }

            try
            {
                var si = shapeImageFactory.Create(
                    dto.ShapeImageDtoId != Guid.Empty ? dto.ShapeImageDtoId : Guid.NewGuid(),
                    dto.FileName,
                    dto.Data,
                    dto.FileExtension
                );

                var result = await repository.CreateAsync(si);
                return OperationResult<ShapeImage>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return OperationResult<ShapeImage>.FailureResult($"Failed to save shape image: {ex.Message}");
            }
        }

        public async Task<OperationResult> UpdateAsync(ShapeImageDto dto)
        {
            if (dto == null)
            {
                return OperationResult.FailureResult("DTO cannot be null.");
            }

            try
            {
                var existingShapeImage = await repository.GetSingleAsync(dto.ShapeImageDtoId);
                if (existingShapeImage == null)
                {
                    return OperationResult.FailureResult($"Image with ID {dto.ShapeImageDtoId} was not found.");
                }

                existingShapeImage.FileName = dto.FileName;
                existingShapeImage.Data = dto.Data;
                existingShapeImage.FileExtension = dto.FileExtension;

                var success = await repository.UpdateAsync(existingShapeImage);
                return success
                    ? OperationResult.SuccessResult()
                    : OperationResult.FailureResult("Failed to update shape image.");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"Error updating shape image: {ex.Message}");
            }
        }

        public async Task<OperationResult> DeleteAsync(Guid id)
        {
            try
            {
                var existingShapeImage = await repository.GetSingleAsync(id);
                if (existingShapeImage == null)
                {
                    return OperationResult.FailureResult($"ShapeImage with ID {id} was not found.");
                }

                var success = await repository.DeleteAsync(existingShapeImage);
                return success
                    ? OperationResult.SuccessResult()
                    : OperationResult.FailureResult("Failed to delete shape image.");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"Error deleting shape image: {ex.Message}");
            }
        }
    }
}

