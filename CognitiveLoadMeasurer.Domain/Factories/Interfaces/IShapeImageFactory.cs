using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories.Interfaces
{
    public interface IShapeImageFactory
    {
        /// <summary>
        /// Creates a ShapeImage given the upload data.
        /// </summary>
        /// <param name="id">The unique identifier for the image.</param>
        /// <param name="fileName">The file name.</param>
        /// <param name="data">The binary data of the image (BLOB).</param>
        /// <param name="fileExtension">The type of image (e.g. Svg, Png, etc.).</param>
        /// <returns>A ShapeImage instance.</returns>
        ShapeImage Create(Guid id, string fileName, byte[] data, string fileExt);
    }
}
