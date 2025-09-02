using SkiaSharp;

namespace CognitiveLoadMeasurer.UseCases.Services
{
    public class ImageUtilitiesService
    {

        public static (int, int) GetImageResolution(string imagePath)
        {
            using var bitmap = SKBitmap.Decode(imagePath);
            int width = bitmap.Width;
            int height = bitmap.Height;
            return (width, height);
        }
    }
}
