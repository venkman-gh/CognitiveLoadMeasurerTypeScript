using Tobii.Research;
using UXI.GazeToolkit;

namespace CognitiveLoadMeasurer.Infrastructure.Factories
{
    public interface IGazeDataFactory
    {
        GazeData CreateFrom(GazeDataEventArgs gazeData);
    }

}
