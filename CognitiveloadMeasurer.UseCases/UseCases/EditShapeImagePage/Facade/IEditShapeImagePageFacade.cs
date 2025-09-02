using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.UseCases.EditShapeImagePage.Facade
{
    public interface IEditShapeImagePageFacade
    {
        Task<OperationResult<ShapeImageDto>> GetShapeImageDtoAsync(Guid id);
        Task<OperationResult> UpdateShapeImageDtoAsync(ShapeImageDto shapeImageDto, string svgCode, string fileName);
        Task<OperationResult<ShapeImage>> SaveShapeImageAsync(Guid id, string fileName, byte[] data);
        Task<OperationResult> CheckIfShapeImageFileNameOccursInDbAsync(string fileName);


    }
}