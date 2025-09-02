using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPage.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPage
{
    public class GetSelectedShapeImagesUseCase : IGetSelectedShapeImagesUseCase
    {
        private readonly IShapeImageRepository repository;
        private readonly IShapeImageDtoFactory dtoFactory;

        public GetSelectedShapeImagesUseCase(IShapeImageRepository repository, IShapeImageDtoFactory dtoFactory)
        {
            this.repository=repository;
            this.dtoFactory=dtoFactory;
        }


        public async Task<OperationResult<List<ShapeImageDto>>> ExecuteAsync(List<Guid> ids)
        {
            var images = await repository.GetAllAsync();
            if (!images.Success)
                return OperationResult<List<ShapeImageDto>>.FailureResult(images.Message);
            var result = images.Data
                .Where(img => ids.Contains(img.Id))
                .Select(img => dtoFactory.Create(img.Id, img.FileName, img.Data, img.FileExtension))
                .ToList();
            return OperationResult<List<ShapeImageDto>>.SuccessResult(result);
        }
    }
}


