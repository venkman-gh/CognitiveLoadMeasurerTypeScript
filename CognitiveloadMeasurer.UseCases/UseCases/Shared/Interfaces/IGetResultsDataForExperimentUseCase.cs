using CognitiveloadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces
{
    public interface IGetResultsDataForExperimentUseCase
    {
        Task<OperationResult<List<ParticipantTaskFlatExportDto>>> ExecuteAsync(Guid expId);
    }
}
