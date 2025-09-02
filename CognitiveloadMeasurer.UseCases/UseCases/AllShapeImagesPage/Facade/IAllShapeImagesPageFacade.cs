using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage.Facade
{
    public interface IAllShapeImagesPageFacade
    {
       //  Task<TaskConfigurationDto> GetTaskConfigurationDtoAsync(Guid taskId);
         Task<OperationResult<List<ShapeImageDto>>> GetShapeImageDtosAsync();
        Task<OperationResult<ShapeImage>> SaveShapeImageAssetAsync(string filePath, string fileName);
        Task<OperationResult> UpdateShapeImageAssetAsync(ShapeImageDto shapeImageDto);
        Task ExportShapeImageAsSvgToDiskAsync(byte[] data, string folderPath, string fileName);
        Task<OperationResult> CheckIfShapeImageIsUsedInTaskConfigurationAsync(Guid id);
        Task DeleteShapeImageAsync(Guid id);
        Task<OperationResult> DeleteShapeImageFromDiskAsync(string filePath);
        bool CheckIfImageExistsOnDisk(string filePath);
        Task<OperationResult> CheckIfShapeImageFileNameOccursInDbAsync(string fileName);
        Task<OperationResult<List<ShapeImageDto>>> GetSelectedShapeImageDtosAsync(List<Guid> shapeImageDtoId);


    }
}