//using CognitiveLoadMeasurer.Domain.Visualizations.Models;
//using CognitiveLoadMeasurer.Domain.Visualizations.Services;
//using Microsoft.Extensions.DependencyInjection;

//namespace CognitiveLoadMeasurer.Domain.Visualizations.Factories
//{
//    public class VisualizationTypeServiceFactory : IVisualizationTypeServiceFactory
//    {
//        private readonly IServiceProvider _serviceProvider;

//        public VisualizationTypeServiceFactory(IServiceProvider serviceProvider)
//        {
//            _serviceProvider = serviceProvider;
//        }

//        public IVisualizationTypeService CreateVisualization(VisualizationSelection visualizationSelection)
//        {
//            if (visualizationSelection?.Visualization == null)
//            {
//                throw new ArgumentNullException(nameof(visualizationSelection), "VisualizationSelection or its Visualization cannot be null.");
//            }

//            var visualization = visualizationSelection.Visualization;

//            return visualization.Name switch
//            {
//                "GazePoints" => _serviceProvider.GetServices<IVisualizationTypeService>().OfType<GazePointService>().FirstOrDefault()
//                    ?? throw new InvalidOperationException("GazePointService not registered."),
//                "Heatmap" => _serviceProvider.GetServices<IVisualizationTypeService>().OfType<HeatmapService>().FirstOrDefault()
//                    ?? throw new InvalidOperationException("HeatmapService not registered."),
//                _ => throw new ArgumentException($"Invalid visualization name: {visualization.Name}")
//            };
//        }


//    }

//}
