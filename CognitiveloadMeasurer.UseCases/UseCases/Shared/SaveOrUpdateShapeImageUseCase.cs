using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Converters;
using SkiaSharp;

namespace CognitiveLoadMeasurer.UseCases.UseCases.Shared
{
    public class SaveOrUpdateShapeImageUseCase : ISaveOrUpdateShapeImageUseCase
    {
        private readonly IShapeImageRepository shapeImageRepository;
        private readonly IShapeImageDtoFactory shapeImageDtoFactory;
        //private readonly ISetImagesFolderPathUseCase setImagesFolderPathUseCase;

        public SaveOrUpdateShapeImageUseCase(
            IShapeImageRepository shapeImageRepository,
            IShapeImageDtoFactory shapeImageDtoFactory
         //   ISetImagesFolderPathUseCase setImagesFolderPathUseCase
            )
        {
            this.shapeImageRepository = shapeImageRepository;
            this.shapeImageDtoFactory = shapeImageDtoFactory;
           // this.setImagesFolderPathUseCase=setImagesFolderPathUseCase;
        }



        /// <summary>
        /// Saves the svg image in the database
        /// </summary>
        /// <param name="sourceFilePath"></param>
        /// <param name="originalFileName"></param>
        /// <returns></returns>

        public async Task<OperationResult<ShapeImage>> UploadShapeImageAsync(string sourceFilePath, string originalFileName)
        {
            var data = await FileDataConverter.ReadFileAsByteArrayAsync(sourceFilePath);
            if (!data.Success)
                return OperationResult<ShapeImage>.FailureResult(data.Message);
            string fileExt = Path.GetExtension(originalFileName); // Original extension uploaded by the user
            string fileName = Path.GetFileNameWithoutExtension(originalFileName);
            Guid newGuid = Guid.NewGuid();
            var shapeImageDto = shapeImageDtoFactory.Create(Guid.NewGuid(), fileName, data.Data, fileExt );
            return await shapeImageRepository.SaveAsync(shapeImageDto);

        }

        public async Task<OperationResult<ShapeImage>> SaveShapeImageAsync(Guid id, string fileName, byte[] data)
        {
           // var dirPath = setImagesFolderPathUseCase.Execute();
            string fileExt = ".svg";
           // var targetFilePath = Path.Combine(dirPath, fileName + "." + SKEncodedImageFormat.Png);
            //await FileDataConverter.ConvertFileToPngAndWriteToFileAsync(targetFilePath, data, fileExt);
            ShapeImageDto shapeImageDto = shapeImageDtoFactory.Create(id, fileName, data, fileExt);
            return await shapeImageRepository.SaveAsync(shapeImageDto);
        }

        /// <summary>
        /// Updates the svg image in the database
        /// </summary>
        /// <param name="The ShapeImageDto"></param>
        /// <returns></returns>

        public async Task<OperationResult> UpdateShapeImageAsync(ShapeImageDto shapeImageDto)
        {
            return await shapeImageRepository.UpdateAsync(shapeImageDto);
        }



    }

}
