using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Repository.Interfaces
{
    public interface IShapeImageRepository
    {
        Task<OperationResult<ShapeImage>> GetByIdAsync(Guid id);
        Task<OperationResult<ShapeImageDto>> GetShapeImageDtoAsync(Guid id);
        Task<OperationResult<List<ShapeImage>>> GetAllAsync();
        Task<OperationResult<ShapeImage>> SaveAsync(ShapeImageDto shapeImageDto);
        Task<OperationResult> UpdateAsync(ShapeImageDto shapeImageDto);
        Task<OperationResult> DeleteAsync(Guid id);

    }
}