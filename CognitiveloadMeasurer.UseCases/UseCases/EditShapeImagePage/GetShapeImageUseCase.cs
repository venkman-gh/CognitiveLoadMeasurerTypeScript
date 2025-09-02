using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.EditShapeImagePage.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.EditShapeImagePage
{
    public class GetShapeImageUseCase: IGetShapeImageUseCase
    {
        private readonly IShapeImageRepository shapeImageRepository;

        public GetShapeImageUseCase(IShapeImageRepository shapeImageRepository)
        {
            this.shapeImageRepository=shapeImageRepository;
        }

        public async Task<OperationResult<ShapeImageDto>> ExecuteAsync(Guid id)
        {
            return await shapeImageRepository.GetShapeImageDtoAsync(id);
        }
    }
}
