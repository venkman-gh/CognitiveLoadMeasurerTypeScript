using CognitiveLoadMeasurer.Domain.Models;
using SkiaSharp;

namespace CognitiveLoadMeasurer.UseCases.Converters
{
    public class ImageFormatTypeConverter
    {
        public static string ConvertImageFormatType(ImageFormatType imageFormatType)
        {
            return imageFormatType switch
            {
                ImageFormatType.Jpeg => "jpeg",
                ImageFormatType.Png => "png",
                ImageFormatType.Bmp => "bmp",
                ImageFormatType.Gif => "gif",
                ImageFormatType.Webp => "webp",
                _ => throw new ArgumentException($"Unsupported image format type: {imageFormatType}"),
            };
        }

        public static SKEncodedImageFormat ConvertImageFormatTypeToSkiaSharp(ImageFormatType imageFormatType)
        {
            return imageFormatType switch
            {
                ImageFormatType.Jpeg => SKEncodedImageFormat.Jpeg,
                ImageFormatType.Png => SKEncodedImageFormat.Png,
                ImageFormatType.Bmp => SKEncodedImageFormat.Bmp,
                ImageFormatType.Gif => SKEncodedImageFormat.Gif,
                ImageFormatType.Webp => SKEncodedImageFormat.Webp,
                _ => throw new ArgumentException($"Unsupported image format type: {imageFormatType}"),
            };
        }
    }

}
