using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPage.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPage
{
    public class GetSolutionShapeImageUseCase: IGetSolutionShapeImageUseCase
    {
        private readonly IShapeImageRepository repository;
        private readonly IShapeImageDtoFactory dtoFactory;

        public GetSolutionShapeImageUseCase(IShapeImageRepository repository, IShapeImageDtoFactory dtoFactory)
        {
            this.repository=repository;
            this.dtoFactory=dtoFactory;
        }


        public async Task<OperationResult<ShapeImageDto>> ExecuteAsync(Guid id)
        {
            var img = await repository.GetByIdAsync(id);
            if (!img.Success)
                return OperationResult<ShapeImageDto>.FailureResult(img.Message);

            var sImg = img.Data;
            var result = dtoFactory.Create(sImg.Id, sImg.FileName, sImg.Data, sImg.FileExtension);
            return OperationResult<ShapeImageDto>.SuccessResult(result);
        }
    }
}

