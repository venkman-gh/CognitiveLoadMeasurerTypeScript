using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.Infrastructure.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Models.Dtos;

namespace CognitiveLoadMeasurer.Infrastructure.Factories
{
    public class EyeMovementVisualizationFactory : IEyeMovementVisualizationFactory
    {
        public EyeMovementVisualizationData Create(EyeMovementDto movement, int sequenceNumber)
        {
            return new EyeMovementVisualizationData
            {
                Timestamp = movement.Timestamp,
                EndTimestamp = movement.EndTimestamp,
                Duration = movement.Duration,
                X = movement.Position?.X ?? 0.0,  
                Y = movement.Position?.Y ?? 0.0,  
                MovementType = movement.MovementType,
                SequenceNumber = sequenceNumber
            };
        }

    }
}
