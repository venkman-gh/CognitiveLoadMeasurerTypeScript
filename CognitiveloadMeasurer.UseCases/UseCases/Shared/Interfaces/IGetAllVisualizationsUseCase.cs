using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;

namespace CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces
{
    public interface IGetAllVisualizationsUseCase
    {
        Task<List<VisualizationDto>> ExecuteAsync();

    }
}