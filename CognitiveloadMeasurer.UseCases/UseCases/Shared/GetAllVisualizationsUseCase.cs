using CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;
using CognitiveLoadMeasurer.UseCases.Visualizations.Repository.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.Shared
{
    public class GetAllVisualizationsUseCase: IGetAllVisualizationsUseCase
    {
        private readonly IVisualizationRepository visualizationRepository;

        public GetAllVisualizationsUseCase(IVisualizationRepository visualizationRepository)
        {
            this.visualizationRepository=visualizationRepository;
        }

        public async Task<List<VisualizationDto>> ExecuteAsync()
        {
            return await visualizationRepository.GetAllVisualizationDtosAsync();
        }
    }
}
