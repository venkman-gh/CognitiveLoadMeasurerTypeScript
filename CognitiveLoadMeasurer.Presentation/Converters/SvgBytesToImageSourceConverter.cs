using SkiaSharp;
using Svg.Skia;
using System.Collections.Concurrent;
using System.Globalization;

namespace CognitiveLoadMeasurer.Presentation.Converters
{
    public class SvgBytesToImageSourceConverter : IValueConverter
    {
        // Use a concurrent dictionary to cache the conversion results.
        private static readonly ConcurrentDictionary<string, ImageSource> _cache = new ConcurrentDictionary<string, ImageSource>();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is byte[] svgBytes && svgBytes.Length > 0)
            {
                // Create a cache key. You could use a hash if necessary.
                var key = System.Convert.ToBase64String(svgBytes);
                if (_cache.TryGetValue(key, out var cachedImage))
                    return cachedImage;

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
                    var imageSource = ImageSource.FromStream(() => new MemoryStream(imageBytes));
                    _cache.TryAdd(key, imageSource);
                    return imageSource;
                }
                catch (Exception)
                {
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