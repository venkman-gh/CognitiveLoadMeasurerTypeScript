using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.UseCases.AllExperimentsPage.Interfaces
{
    public interface IDeleteExperimentUseCase
    {
        Task<OperationResult> DeleteExperimentAsync(ExperimentDto expDto);
    }
}