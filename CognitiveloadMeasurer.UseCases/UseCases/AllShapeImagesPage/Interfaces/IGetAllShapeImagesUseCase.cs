using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage.Interfaces
{
    public interface IGetAllShapeImagesUseCase
    {
        Task<OperationResult<List<ShapeImageDto>>> ExecuteAsync();
    }
}