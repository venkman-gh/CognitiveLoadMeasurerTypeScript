using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPage.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage.Facade
{
    public class AllShapeImagesPageFacade: IAllShapeImagesPageFacade
    {
        private readonly IGetAllShapeImagesUseCase getAllShapeImagesUseCase;
        private readonly ISaveOrUpdateShapeImageUseCase saveOrUpdateShapeImageUseCase;
        private readonly IDeleteShapeImageUseCase deleteShapeImageUseCase;
        private readonly IDeleteShapeImageFromDiskUseCase deleteShapeImageFromDiskUseCase;
        private readonly IExportShapeImageAsSvgToDiskUseCase saveShapeImageAsSvgToDiskUseCase;
        private readonly ICheckIfFileExistsOnDiskUseCase checkIfFileExistsOnDiskUseCase;
       // private readonly ISetImagesFolderPathUseCase setImageFilePathUseCase;
        private readonly IGetSelectedShapeImagesUseCase getSelectedShapeImagesUseCase;
        private readonly ICheckIfShapeImageFileNameOccursInDbUseCase checkIfShapeImageFileNameOccursInDbUseCase;

        public AllShapeImagesPageFacade(
            IGetAllShapeImagesUseCase getAllShapeImagesUseCase, 
            ISaveOrUpdateShapeImageUseCase saveOrUpdateShapeImageUseCase,
            IDeleteShapeImageUseCase deleteShapeImageUseCase,
            IDeleteShapeImageFromDiskUseCase deleteShapeImageFromDiskUseCase,
            IExportShapeImageAsSvgToDiskUseCase saveShapeImageAsSvgToDiskUseCase,
            ICheckIfFileExistsOnDiskUseCase checkIfFileExistsOnDiskUseCase,
            IGetSelectedShapeImagesUseCase getSelectedShapeImagesUseCase,
            ICheckIfShapeImageFileNameOccursInDbUseCase checkIfShapeImageFileNameOccursInDbUseCase
            ) 
        {
            this.getAllShapeImagesUseCase=getAllShapeImagesUseCase;
            this.saveOrUpdateShapeImageUseCase=saveOrUpdateShapeImageUseCase;
            this.deleteShapeImageUseCase=deleteShapeImageUseCase;
            this.deleteShapeImageFromDiskUseCase=deleteShapeImageFromDiskUseCase;
            this.saveShapeImageAsSvgToDiskUseCase=saveShapeImageAsSvgToDiskUseCase;
            this.checkIfFileExistsOnDiskUseCase=checkIfFileExistsOnDiskUseCase;
            this.getSelectedShapeImagesUseCase=getSelectedShapeImagesUseCase;
            this.checkIfShapeImageFileNameOccursInDbUseCase=checkIfShapeImageFileNameOccursInDbUseCase;
        }


        public async Task<OperationResult<List<ShapeImageDto>>> GetShapeImageDtosAsync()
        {
            return await getAllShapeImagesUseCase.ExecuteAsync();
        }

        public async Task<OperationResult<ShapeImage>> SaveShapeImageAssetAsync(string filePath, string fileName)
        {
            return await saveOrUpdateShapeImageUseCase.UploadShapeImageAsync(filePath, fileName);
        }

        public async Task<OperationResult> UpdateShapeImageAssetAsync(ShapeImageDto shapeImageDto)
        {
            return await saveOrUpdateShapeImageUseCase.UpdateShapeImageAsync(shapeImageDto);
        }

        public async Task DeleteShapeImageAsync(Guid id)
        {
            await deleteShapeImageUseCase.ExecuteAsync(id);
        }

        public async Task<OperationResult> CheckIfShapeImageIsUsedInTaskConfigurationAsync(Guid id)
        {
            return await deleteShapeImageUseCase.IsShapeImageReferencedAsync(id);
        }


        public async Task<OperationResult> DeleteShapeImageFromDiskAsync(string filePath)
        {
            return await deleteShapeImageFromDiskUseCase.ExecuteAsync(filePath);
        }

        public async Task ExportShapeImageAsSvgToDiskAsync(byte[] data, string folderPath, string fileName)
        {
            await saveShapeImageAsSvgToDiskUseCase.ExecuteAsync(data, folderPath, fileName);
        }

        public async Task<OperationResult> CheckIfShapeImageFileNameOccursInDbAsync(string fileName)
        {
            return await checkIfShapeImageFileNameOccursInDbUseCase.ExecuteAsync(fileName);
        }

        public bool CheckIfImageExistsOnDisk(string filePath)
        {
            return checkIfFileExistsOnDiskUseCase.Execute(filePath);
        }

        public async Task<OperationResult<List<ShapeImageDto>>> GetSelectedShapeImageDtosAsync(List<Guid> shapeImageDtoId)
        {
            return await getSelectedShapeImagesUseCase.ExecuteAsync(shapeImageDtoId);
        }




    }
}
