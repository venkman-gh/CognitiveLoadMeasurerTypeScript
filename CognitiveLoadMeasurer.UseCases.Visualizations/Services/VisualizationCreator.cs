using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.UseCases.Visualizations.Factories.Interfaces;
using SkiaSharp;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Services
{
    //This class orchestrates which visualization should be created
    public class VisualizationCreator
    {
        private readonly IVisualizationRendererFactory visualizationRendererFactory;

        public VisualizationCreator(IVisualizationRendererFactory visualizationRendererFactory)
        {
            this.visualizationRendererFactory = visualizationRendererFactory;
        }

        public async Task<bool> CreateVisualizationAsync
        (
            VisualizationContext context,
            IEnumerable<IVisualizationData> inputData,
            string outputFolder,
            string fileName,
            string extension
        )
        {
            if (context == null)
            {
                return false;
            }

            if (inputData == null || !inputData.Any())
            {
                return false;
            }

            var renderer = visualizationRendererFactory.CreateRenderer(context.Visualization);

            renderer.Initialize(context, inputData);
            renderer.Draw();

            var outputImagePath = Path.Combine(outputFolder, $"{fileName}_{context.Visualization.Name}.{extension}");

            await renderer.SaveImageAsync(outputImagePath, SKEncodedImageFormat.Png);

            return true;
        }
    }
}
