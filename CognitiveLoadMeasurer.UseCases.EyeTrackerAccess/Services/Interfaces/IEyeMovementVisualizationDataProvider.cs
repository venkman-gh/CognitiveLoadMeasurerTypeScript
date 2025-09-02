using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models;

namespace CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Services.Interfaces
{
    public interface IEyeMovementVisualizationDataProvider
    {
        Task<OperationResult<IEnumerable<EyeMovementVisualizationData>>> GetVisualizationDataAsync(double imgWidth, double imgHeight);
    }


}
