using CognitiveLoadMeasurer.Domain.Models;
using SkiaSharp;
using Svg.Skia;

namespace CognitiveLoadMeasurer.UseCases.Converters
{
    public static class FileDataConverter
    {
        public static async Task<OperationResult<byte[]>> ReadFileAsByteArrayAsync(string filePath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filePath))
                    return OperationResult<byte[]>.FailureResult("File path cannot be null or empty.");

                var bytes = await File.ReadAllBytesAsync(filePath);
                return OperationResult<byte[]>.SuccessResult(bytes);
            }
            catch (Exception ex)
            {
                return OperationResult<byte[]>.FailureResult("Error reading file: " + ex.Message);
            }
        }

        public static async Task<OperationResult> WriteByteArrayToFileAsync(string filePath, byte[] data)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filePath))
                    return OperationResult.FailureResult("File path cannot be null or empty.");
                if (data == null)
                    return OperationResult.FailureResult("Data cannot be null.");

                await File.WriteAllBytesAsync(filePath, data);
                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult("Error writing file: " + ex.Message);
            }
        }

        public static OperationResult<byte[]> StreamToByteArray(Stream stream)
        {
            try
            {
                if (stream == null)
                    return OperationResult<byte[]>.FailureResult("Stream cannot be null.");

                using var ms = new MemoryStream();
                stream.CopyTo(ms);
                return OperationResult<byte[]>.SuccessResult(ms.ToArray());
            }
            catch (Exception ex)
            {
                return OperationResult<byte[]>.FailureResult("Error converting stream: " + ex.Message);
            }
        }

        public static OperationResult<MemoryStream> ByteArrayToMemoryStream(byte[] data)
        {
            try
            {
                if (data == null)
                    return OperationResult<MemoryStream>.FailureResult("Data cannot be null.");

                return OperationResult<MemoryStream>.SuccessResult(new MemoryStream(data));
            }
            catch (Exception ex)
            {
                return OperationResult<MemoryStream>.FailureResult("Error creating memory stream: " + ex.Message);
            }
        }

        public static async Task<OperationResult> WriteSvgByteArrayToFileAsync(string filePath, byte[] data)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filePath))
                    return OperationResult.FailureResult("File path cannot be null or empty.");
                if (!filePath.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
                    return OperationResult.FailureResult("File path must have a .svg extension.");
                if (data == null || data.Length == 0)
                    return OperationResult.FailureResult("SVG data cannot be null or empty.");

                await File.WriteAllBytesAsync(filePath, data);
                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult("Error writing SVG file: " + ex.Message);
            }
        }

        public static async Task<OperationResult<byte[]>> ConvertFileToPngAsync(byte[] data, string fileExtension)
        {
            try
            {
                if (data == null || data.Length == 0)
                    return OperationResult<byte[]>.FailureResult("Input data is empty.");
                if (string.IsNullOrWhiteSpace(fileExtension))
                    return OperationResult<byte[]>.FailureResult("File extension is required.");

                byte[] pngBytes = await Task.Run(() =>
                {
                    if (string.Equals(fileExtension, ".svg", StringComparison.OrdinalIgnoreCase))
                    {
                        using var ms = new MemoryStream(data);
                        var svg = new SKSvg();
                        var picture = svg.Load(ms);
                        if (picture == null)
                            throw new Exception("Failed to load SVG data.");

                        int width = (int)Math.Ceiling(picture.CullRect.Width);
                        int height = (int)Math.Ceiling(picture.CullRect.Height);
                        if (width <= 0) width = 100;
                        if (height <= 0) height = 100;

                        using var bitmap = new SKBitmap(width, height);
                        using var canvas = new SKCanvas(bitmap);
                        canvas.Clear(SKColors.Transparent);
                        canvas.DrawPicture(picture);
                        canvas.Flush();

                        using var image = SKImage.FromBitmap(bitmap);
                        using var encodedData = image.Encode(SKEncodedImageFormat.Png, 100);
                        return encodedData.ToArray();
                    }
                    else
                    {
                        using var ms = new MemoryStream(data);
                        using var bitmap = SKBitmap.Decode(ms);
                        if (bitmap == null)
                            throw new Exception("Failed to decode image data.");

                        using var image = SKImage.FromBitmap(bitmap);
                        using var encodedData = image.Encode(SKEncodedImageFormat.Png, 100);
                        return encodedData.ToArray();
                    }
                });

                return OperationResult<byte[]>.SuccessResult(pngBytes);
            }
            catch (Exception ex)
            {
                return OperationResult<byte[]>.FailureResult("Error converting file to PNG: " + ex.Message);
            }
        }

        public static async Task<OperationResult> ConvertFileToPngAndWriteToFileAsync(string targetFilePath, byte[] data, string fileExtension)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(targetFilePath))
                    return OperationResult.FailureResult("Target file path cannot be null or empty.");
                if (!targetFilePath.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                    return OperationResult.FailureResult("Target file path must have a .png extension.");

                var conversionResult = await ConvertFileToPngAsync(data, fileExtension);
                if (!conversionResult.Success)
                    return OperationResult.FailureResult(conversionResult.Message);

                var writeResult = await WriteByteArrayToFileAsync(targetFilePath, conversionResult.Data);
                return writeResult;
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult("Error writing PNG file: " + ex.Message);
            }
        }
    }
}
