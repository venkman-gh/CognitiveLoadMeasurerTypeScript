using Svg.Skia;
using System.Text;

namespace CognitiveLoadMeasurer.UseCases.Services
{
    public static class SvgValidator
    {
        public static bool IsSvgValid(string svg)
        {
            if (string.IsNullOrWhiteSpace(svg))
                return false;

            // Basic check: does it start with <svg ?
            if (!svg.Trim().StartsWith("<svg", StringComparison.OrdinalIgnoreCase))
                return false;

            // Try loading the SVG using SkiaSharp
            try
            {
                var svgParser = new SKSvg();
                byte[] svgBytes = Encoding.UTF8.GetBytes(svg);
                using var stream = new MemoryStream(svgBytes);
                svgParser.Load(stream);
                return svgParser.Picture != null;
            }
            catch
            {
                return false;
            }

        }
    }
}