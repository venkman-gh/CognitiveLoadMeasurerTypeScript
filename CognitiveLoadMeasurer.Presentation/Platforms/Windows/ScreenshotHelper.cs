using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using System.Drawing;

namespace CognitiveLoadMeasurer.Presentation.Platforms.Windows
{
    public class ScreenshotHelper : IScreenshotHelper
    {
        private Rectangle GetPrimaryScreenBounds()
        {
            var displayInfo = DeviceDisplay.MainDisplayInfo;
            int width = (int)displayInfo.Width;
            int height = (int)displayInfo.Height;
            return new Rectangle(0, 0, width, height);
        }

        private System.Drawing.Imaging.ImageFormat GetImageFormat(ImageFormatType formatType)
        {
            return formatType switch
            {
                ImageFormatType.Jpeg => System.Drawing.Imaging.ImageFormat.Jpeg,
                ImageFormatType.Bmp => System.Drawing.Imaging.ImageFormat.Bmp,
                ImageFormatType.Gif => System.Drawing.Imaging.ImageFormat.Gif,
                _ => System.Drawing.Imaging.ImageFormat.Png,
            };
        }

        private Bitmap CopyFromScreen(Rectangle bounds)
        {
            try
            {
                var image = new Bitmap(bounds.Width, bounds.Height);
                using var graphics = Graphics.FromImage(image);
                graphics.CopyFromScreen(System.Drawing.Point.Empty, System.Drawing.Point.Empty, bounds.Size);
                return image;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public OperationResult TakeAndSave(string path, ImageFormatType formatType)
        {
            try
            {
                var bounds = GetPrimaryScreenBounds();
                using var image = CopyFromScreen(bounds);
                if (image == null)
                {
                    return OperationResult.FailureResult("Failed to capture screenshot.");
                }

                image.Save(path, GetImageFormat(formatType));
                return OperationResult.SuccessResult($"Screenshot saved successfully at {path}.");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"Error saving screenshot: {ex.Message}");
            }
        }
    }
}
