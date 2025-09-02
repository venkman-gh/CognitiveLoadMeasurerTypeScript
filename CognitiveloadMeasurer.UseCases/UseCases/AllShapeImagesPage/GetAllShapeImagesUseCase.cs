using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage
{
    public class GetAllShapeImagesUseCase : IGetAllShapeImagesUseCase
    {
        private readonly IShapeImageRepository _repository;
        private readonly IShapeImageDtoFactory _dtoFactory;

        public GetAllShapeImagesUseCase(IShapeImageRepository repository, IShapeImageDtoFactory dtoFactory)
        {
            _repository = repository;
            _dtoFactory = dtoFactory;
        }

        public async Task<OperationResult<List<ShapeImageDto>>> ExecuteAsync()
        {
            var images = await _repository.GetAllAsync();
            if (!images.Success)
                return OperationResult<List<ShapeImageDto>>.FailureResult(images.Message);

            // Map each domain entity to a DTO.
            var result= images.Data.Select(img => _dtoFactory.Create(
                                            img.Id,
                                            img.FileName,
                                            img.Data,
                                            img.FileExtension
                                         ))
                         .ToList();
            return OperationResult<List<ShapeImageDto>>.SuccessResult(result);
        }
    }

}
