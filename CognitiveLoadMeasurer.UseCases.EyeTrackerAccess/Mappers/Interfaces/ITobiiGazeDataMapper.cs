using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using Tobii.Research;

namespace CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Mappers.Interfaces
{
    public interface ITobiiGazeDataMapper
    {
        IEnumerable<GazeVisualizationData> Map(
            IEnumerable<GazeDataEventArgs> rawData,
            double screenWidth,
            double screenHeight);
    }

}
