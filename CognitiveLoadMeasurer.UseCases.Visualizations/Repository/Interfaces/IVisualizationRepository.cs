using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Repository.Interfaces
{
    public interface IVisualizationRepository
    {
        Task<List<Visualization>> GetAllAsync();
        Task<List<VisualizationDto>> GetAllVisualizationDtosAsync();
        Task<Visualization?> GetByIdAsync(Guid id, bool trackChanges = true);

        Task<VisualizationDto> GetVisualizationDtoByIdAsync(Guid id);
        Task<Visualization> SaveAsync(VisualizationDto dto);
        Task SaveAllAsync(List<VisualizationDto> dtos);
        Task<bool> UpdateAsync(VisualizationDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}