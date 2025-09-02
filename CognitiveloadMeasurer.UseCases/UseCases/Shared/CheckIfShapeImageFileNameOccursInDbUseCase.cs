using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.Shared
{
    public class CheckIfShapeImageFileNameOccursInDbUseCase: ICheckIfShapeImageFileNameOccursInDbUseCase
    {
        private readonly IShapeImageRepository shapeImageRepository;

        public CheckIfShapeImageFileNameOccursInDbUseCase(IShapeImageRepository shapeImageRepository)
        {
            this.shapeImageRepository=shapeImageRepository;
        }

        public async Task<OperationResult> ExecuteAsync(string fileName)
        {
            var allShapeImages = await shapeImageRepository.GetAllAsync();
            if (!allShapeImages.Success)
                return OperationResult.FailureResult(allShapeImages.Message);
            var result = allShapeImages.Data.Any(si => si.FileName == fileName);
            if (result)
            {
                return OperationResult.FailureResult("Name occurs in database");

            }
            return OperationResult.SuccessResult();
        }
    }
}
