using Microsoft.Maui.Controls;

namespace CognitiveLoadMeasurer.Presentation.Converters
{
    public class SvgToPngImageSourceConverter //: IValueConverter
    {
        //public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        //{
        //    // Assume value is the file path to the SVG
        //    var svgFilePath = value as string;
        //    if (string.IsNullOrWhiteSpace(svgFilePath) || !File.Exists(svgFilePath))
        //        return null;

        //    try
        //    {
        //        // Open the SVG file and load it with SKSvg
        //        using var stream = File.OpenRead(svgFilePath);
        //        var svg = new SKSvg();
        //        svg.Load(stream);

        //        // Determine dimensions from the SVG's picture
        //        var picture = svg.Picture;
        //        if (picture == null)
        //            return null;
        //        var width = (int)picture.CullRect.Width;
        //        var height = (int)picture.CullRect.Height;

        //        // Render the SVG to a bitmap using SkiaSharp
        //        using var bitmap = new SKBitmap(width, height);
        //        using var canvas = new SKCanvas(bitmap);
        //        canvas.Clear(SKColors.Transparent);
        //        canvas.DrawPicture(picture);
        //        canvas.Flush();

        //        // Encode the bitmap as PNG
        //        using var image = SKImage.FromBitmap(bitmap);
        //        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        //        byte[] pngBytes = data.ToArray();

        //        return ImageSource.FromStream(() => new MemoryStream(pngBytes));
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the error, if necessary
        //        return null;
        //    }
        //}

        //public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
