using CognitiveloadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsHomePage.Interfaces
{
    public interface ISaveResultsToDiskUseCase
    {
        Task<OperationResult> ExportResultsToCsvAsync(List<ParticipantTaskFlatExportDto> items, string expTitle);
        string GetOutputFolder(string folderTitle);
    }
}