using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.UseCases.EditShapeImagePage.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces;
using System.Text;

namespace CognitiveLoadMeasurer.UseCases.UseCases.EditShapeImagePage.Facade
{
    public class EditShapeImagePageFacade: IEditShapeImagePageFacade
    {
        private readonly IGetShapeImageUseCase getShapeImageUseCase;
        private readonly ISaveOrUpdateShapeImageUseCase saveOrUpdateShapeImageUseCase;
        private readonly ICheckIfShapeImageFileNameOccursInDbUseCase checkIfShapeImageFileNameOccursInDbUseCase;

        public EditShapeImagePageFacade(
            IGetShapeImageUseCase getShapeImageUseCase, 
            ISaveOrUpdateShapeImageUseCase saveOrUpdateShapeImageUseCase,
            ICheckIfShapeImageFileNameOccursInDbUseCase checkIfShapeImageFileNameOccursInDbUseCase
            )
        {
            this.getShapeImageUseCase=getShapeImageUseCase;
            this.saveOrUpdateShapeImageUseCase=saveOrUpdateShapeImageUseCase;
            this.checkIfShapeImageFileNameOccursInDbUseCase=checkIfShapeImageFileNameOccursInDbUseCase;
        }
        public async Task<OperationResult<ShapeImageDto>> GetShapeImageDtoAsync(Guid id)
        {
            return await getShapeImageUseCase.ExecuteAsync(id);
        }

        public async Task<OperationResult> UpdateShapeImageDtoAsync(ShapeImageDto shapeImageDto, string svgCode, string fileName)
        {
            if (shapeImageDto == null)
            {
                return OperationResult.FailureResult("ShapeImageDto cannot be null");
            }
            byte[] svgBytes = Encoding.UTF8.GetBytes(svgCode);
            if (svgBytes.Length > 0)
            {
                shapeImageDto.Data = svgBytes;
            }
            shapeImageDto.FileName = fileName;
            return await saveOrUpdateShapeImageUseCase.UpdateShapeImageAsync(shapeImageDto);
        }


        public async Task<OperationResult> CheckIfShapeImageFileNameOccursInDbAsync(string fileName)
        {
            return await checkIfShapeImageFileNameOccursInDbUseCase.ExecuteAsync(fileName);
        }

        public async Task<OperationResult<ShapeImage>> SaveShapeImageAsync(Guid id, string fileName, byte[] data)
        {
            return await saveOrUpdateShapeImageUseCase.SaveShapeImageAsync(id, fileName, data);
        }
    }
}
