using SkiaSharp;
using Svg.Skia;
using System.Globalization;
using System.Text;

namespace CognitiveLoadMeasurer.Presentation.Converters
{
    public class SvgToImageSourceConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string svgCode && !string.IsNullOrWhiteSpace(svgCode))
            {
                try
                {
                    // Convert the SVG code into a byte array stream.
                    byte[] svgBytes = Encoding.UTF8.GetBytes(svgCode);
                    using var svgStream = new MemoryStream(svgBytes);

                    // Load the SVG.
                    var svg = new SKSvg();
                    svg.Load(svgStream);

                    // Determine the canvas size.
                    var picture = svg.Picture;
                    if (picture == null)
                        return null;

                    int width = (int)picture.CullRect.Width;
                    int height = (int)picture.CullRect.Height;
                    if (width <= 0 || height <= 0)
                        return null;

                    var info = new SKImageInfo(width, height);

                    // Render the SVG into a bitmap.
                    using var bitmap = new SKBitmap(info);
                    using var canvas = new SKCanvas(bitmap);
                    canvas.Clear(SKColors.Transparent);
                    canvas.DrawPicture(picture);
                    canvas.Flush();

                    using var image = SKImage.FromBitmap(bitmap);
                    using var data = image.Encode(SKEncodedImageFormat.Png, 100);
                    byte[] imageBytes = data.ToArray();
                    return ImageSource.FromStream(() => new MemoryStream(imageBytes));
                }
                catch (Exception ex)
                {
                    // Optionally handle exceptions (log, return a default image, etc.)
                    return null;
                }
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
