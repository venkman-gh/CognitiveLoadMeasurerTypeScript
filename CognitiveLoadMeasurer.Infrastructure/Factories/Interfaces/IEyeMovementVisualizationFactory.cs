using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Models.Dtos;

namespace CognitiveLoadMeasurer.Infrastructure.Factories.Interfaces
{
    public interface IEyeMovementVisualizationFactory
    {
        EyeMovementVisualizationData Create(EyeMovementDto movement, int sequenceNumber);
    }

}
