using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.UseCases.Visualizations.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Services;
using CognitiveLoadMeasurer.UseCases.Visualizations.Services.Interfaces;

namespace CognitiveLoadMeasurer.Domain.Visualizations.Factories
{
    public class VisualizationRendererFactory : IVisualizationRendererFactory
    {
        public IVisualizationRenderer CreateRenderer(Visualization visual)
        {
            return visual.VisualizationType switch
            {
                VisualizationType.GazeHeatmap => new GazeHeatmapRenderer(),
                VisualizationType.GazePoints => new GazePointRenderer(),
                VisualizationType.Scanpath => new EyeMovementRenderer(),
                _ => throw new NotSupportedException("Unknown visualization type")
            };
        }   


    }


}
