using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.Repository.Interfaces
{
    public interface IResearcherRepository
    {
        Task<OperationResult> DeleteAsync(Guid id);
        Task<OperationResult<Researcher>> GetByIdAsync(Guid id);
        Task<OperationResult<List<Researcher>>> GetAllAsync();
        Task<OperationResult<Researcher>> SaveAsync(ResearcherDto researcher);
        Task<OperationResult> UpdateAsync(ResearcherDto researcher);
    }
}
