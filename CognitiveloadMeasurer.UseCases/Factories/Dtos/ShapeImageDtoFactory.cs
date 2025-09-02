using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos
{
    public class ShapeImageDtoFactory: IShapeImageDtoFactory
    {
        public ShapeImageDto Create(Guid id, string fileName, byte[] data, string fileExtension )
        {
            return new ShapeImageDto
                {
                    ShapeImageDtoId = id,
                    FileName = fileName,
                    
                    Data = data,
                    FileExtension = fileExtension,
            };         
        }
    }

}


