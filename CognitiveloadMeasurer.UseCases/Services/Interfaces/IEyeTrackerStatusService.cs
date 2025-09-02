using CognitiveLoadMeasurer.Domain.Models;
using Tobii.Research;

namespace CognitiveLoadMeasurer.UseCases.Services.Interfaces
{
    public interface IEyeTrackerStatusService
    {
        Task<EyeTrackerStatusResult> CheckConnectionAsync();

    }
}
