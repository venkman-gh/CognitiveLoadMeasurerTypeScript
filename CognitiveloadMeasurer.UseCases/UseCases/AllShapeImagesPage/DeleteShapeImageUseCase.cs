using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Svg;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage
{
    public class DeleteShapeImageUseCase: IDeleteShapeImageUseCase
    {
        private readonly IShapeImageRepository shapeImageRepository;
        private readonly ITaskConfigurationRepository taskConfigurationRepository;

        public DeleteShapeImageUseCase
        (
            IShapeImageRepository shapeImageRepository,
            ITaskConfigurationRepository taskConfigurationRepository
        )
        {
            this.shapeImageRepository=shapeImageRepository;
            this.taskConfigurationRepository=taskConfigurationRepository;
        }

        public async Task<OperationResult> IsShapeImageReferencedAsync(Guid shapeImageId)
        {
            // Check if any TaskConfiguration has this shape image as its solution
            // or is referenced in its associated TaskConfigurationShapeImageDtos.
            var tasks = await taskConfigurationRepository.GetAllAsync();
            if (!tasks.Success)
                return OperationResult.FailureResult(tasks.Message);
            bool isReferenced = tasks.Data.Any(tc =>
                tc.SolutionShapeImageId == shapeImageId ||
                tc.TaskConfigurationShapeImages.Any(tsi => tsi.Id == shapeImageId)
                );

            return OperationResult.SuccessResult();
        }

        public async Task ExecuteAsync(Guid shapeImageId)
        {
            // Check if any TaskConfiguration has this shape image as its solution
            // or is referenced in its associated TaskConfigurationShapeImageDtos.
            await shapeImageRepository.DeleteAsync(shapeImageId);
        }
    }
}
