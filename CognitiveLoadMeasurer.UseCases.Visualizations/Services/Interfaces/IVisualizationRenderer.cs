using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using SkiaSharp;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Services.Interfaces
{
    public interface IVisualizationRenderer
    {
        void Initialize(VisualizationContext context, IEnumerable<IVisualizationData> data);
        void Draw();
        Task<bool> SaveImageAsync(string outputPath, SKEncodedImageFormat format);
    }

    public interface IVisualizationRenderer<T> : IVisualizationRenderer where T : IVisualizationData
    {
        void Initialize(VisualizationContext context, IEnumerable<T> data);
    }


}
