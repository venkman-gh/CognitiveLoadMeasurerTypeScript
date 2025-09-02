using CognitiveLoadMeasurer.Domain.Models;
using Microsoft.Maui.Graphics;
using SkiaSharp;

namespace CognitiveLoadMeasurer.Presentation.Helpers
{
    public static class ChartCaptureExtensions
    {
        /// <summary>
        /// Captures the specified MAUI IView (e.g. Grid, ContentView, Chart) and saves it as a PNG to the given path.
        /// </summary>
        /// <param name="view">Any MAUI visual element (Grid, Chart, StackLayout, etc.)</param>
        /// <param name="fullPath">Full file path to save the PNG to (e.g., Path.Combine(..., "chart.png"))</param>
        /// <returns>OperationResult containing file path on success or error message on failure</returns>
        public static async Task<OperationResult<string>> CaptureAndSaveAsPngAsync(this IView view, string outputFolder, string fileName)
        {
            try
            {
                var result = await view.CaptureAsync();
                if (result is null)
                    return OperationResult<string>.FailureResult("Unable to capture view (null result).");

                var stream = await result.OpenReadAsync();
                if (stream is null)
                    return OperationResult<string>.FailureResult("Failed to open render stream.");

                using var image = SKBitmap.Decode(stream);
                var fullPath = Path.Combine(outputFolder, fileName);
                using var output = File.OpenWrite(fullPath);
                using var skImage = SKImage.FromBitmap(image);
                using var data = skImage.Encode(SKEncodedImageFormat.Png, 100);
                data.SaveTo(output);

                return OperationResult<string>.SuccessResult(fullPath, "Chart saved successfully.");
            }
            catch (Exception ex)
            {
                return OperationResult<string>.FailureResult($"Capture failed: {ex.Message}");
            }
        }
    }
}
