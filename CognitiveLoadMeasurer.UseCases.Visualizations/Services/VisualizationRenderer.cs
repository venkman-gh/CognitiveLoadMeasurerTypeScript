using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.UseCases.Visualizations.Services.Interfaces;
using SkiaSharp;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Services
{

    //It has behavior(i.e.methods like Draw(), Initialize()).
    //It transforms data into visual output(rendered image).
    //It does not represent a passive structure like a DTO or Entity.
    //It does not call infrastructure APIs (like file pickers, UI, etc.) directly — only draws using SkiaSharp.
    //This is a domain service.
    // It performs pure logic on domain-specific data(GazeVisualizationData)
    //It encapsulates a domain concept: “how to render a gaze heatmap”
    //It depends on domain abstractions(IVisualizationData, VisualizationRenderContext)
    //It’s a stateless behavior object (aside from internal rendering state like Context.Image)


    public abstract class VisualizationRenderer<T> : IVisualizationRenderer<T> where T : IVisualizationData
    {
        protected VisualizationContext BaseContext { get; private set; }
        protected IEnumerable<T> Data { get; private set; }

        public void Initialize(VisualizationContext context, IEnumerable<T> data)
        {
            BaseContext = context ?? throw new ArgumentNullException(nameof(context));
            Data = data ?? throw new ArgumentNullException(nameof(data));

            if (BaseContext is IGazeVisualizationContext gazeContext)
            {
                LoadScreenshotImage(gazeContext);
            }
        }

        void IVisualizationRenderer.Initialize(VisualizationContext context, IEnumerable<IVisualizationData> data)
        {
            Initialize(context, data.Cast<T>());
        }

        public abstract void Draw();

        private void LoadScreenshotImage(IGazeVisualizationContext context)
        {
            if (string.IsNullOrWhiteSpace(context.ScreenshotPath) || !File.Exists(context.ScreenshotPath))
                throw new FileNotFoundException("Screenshot image not found at the specified path.");

            using var stream = File.OpenRead(context.ScreenshotPath);
            context.ScreenshotImage = SKBitmap.Decode(stream);
        }

        public async Task<bool> SaveImageAsync(string outputPath, SKEncodedImageFormat format)
        {
            try
            {
                if (BaseContext is IGazeVisualizationContext gazeContext && gazeContext.ScreenshotImage != null)
                {
                    using var image = SKImage.FromBitmap(gazeContext.ScreenshotImage);
                    using var data = image.Encode(format, 100);
                    using var stream = File.OpenWrite(outputPath);
                    await stream.WriteAsync(data.ToArray(), 0, (int)data.Size);
                    return true;
                }
                else
                {
                    throw new InvalidOperationException("No image loaded to save.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving image: {ex.Message}");
                return false;
            }
        }
    }

}
