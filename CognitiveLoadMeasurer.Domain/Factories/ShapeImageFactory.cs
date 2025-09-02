using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Interfaces;
using System;

namespace CognitiveLoadMeasurer.UseCases.Factories
{
    public class ShapeImageFactory : IShapeImageFactory
    {
        public ShapeImage Create(Guid id, string fileName, byte[] data, string fileExt)
        {
            return new ShapeImage
            {
                Id = id,
                FileName = fileName,
                Data = data,
                FileExtension = fileExt,

            };
        }
    }
}
