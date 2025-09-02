using SkiaSharp;
using Svg.Skia;

namespace CognitiveLoadMeasurer.Presentation.Services
{
    public static class SvgImageHelper
    {
        public static ImageSource ConvertSvgBytesToImageSource(byte[] svgBytes)
        {
            if (svgBytes == null || svgBytes.Length == 0)
                return null;

            try
            {
                using var svgStream = new MemoryStream(svgBytes);
                var svg = new SKSvg();
                svg.Load(svgStream);
                var picture = svg.Picture;
                if (picture == null)
                    return null;

                int width = (int)picture.CullRect.Width;
                int height = (int)picture.CullRect.Height;
                if (width <= 0 || height <= 0)
                    return null;

                var info = new SKImageInfo(width, height);
                using var bitmap = new SKBitmap(info);
                using (var canvas = new SKCanvas(bitmap))
                {
                    canvas.Clear(SKColors.Transparent);
                    canvas.DrawPicture(picture);
                    canvas.Flush();
                }
                using var image = SKImage.FromBitmap(bitmap);
                using var data = image.Encode(SKEncodedImageFormat.Png, 100);
                byte[] imageBytes = data.ToArray();
                return ImageSource.FromStream(() => new MemoryStream(imageBytes));
            }
            catch (Exception)
            {
                // Optionally log the exception.
                return null;
            }
        }
    }
}