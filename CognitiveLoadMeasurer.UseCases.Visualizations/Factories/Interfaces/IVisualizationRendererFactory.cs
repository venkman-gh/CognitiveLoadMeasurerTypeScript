using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.UseCases.Visualizations.Services.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Factories.Interfaces
{
    public interface IVisualizationRendererFactory
    {
        IVisualizationRenderer CreateRenderer(Visualization visual);
    }
}
