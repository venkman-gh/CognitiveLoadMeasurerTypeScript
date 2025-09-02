using CognitiveloadMeasurer.UseCases.Models.Dtos;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsHomePage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using System.Globalization;
using System.Text;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsHomePage
{
    public class SaveResultsToDiskUseCase: ISaveResultsToDiskUseCase
    {
        private readonly IFileDirectoryManager fileDirectoryManager;
        private readonly IDataTransferService dataTransferService;
        private readonly ILocalAppSettings localAppSettings;

        public SaveResultsToDiskUseCase(
            IFileDirectoryManager fileDirectoryManager, 
            IDataTransferService dataTransferService, 
            ILocalAppSettings localAppSettings
        )
        {
            this.fileDirectoryManager=fileDirectoryManager;
            this.dataTransferService=dataTransferService;
            this.localAppSettings=localAppSettings;
        }
        public async Task<OperationResult> ExportResultsToCsvAsync(List<ParticipantTaskFlatExportDto> items, string expTitle)
        {
            var outputFolder = GetOutputFolder(string.Empty); //export to the root of the experiment folder

            var fileName = $"{expTitle}_experimentResults.csv";
            var sb = new StringBuilder();

            // CSV header
            sb.AppendLine("ResearcherFirstName,ResearcherLastName,ExperimentTitle,ExperimentDescription,ExperimentDebriefingDescription,TaskId,TaskNr,TaskDescription,TaskRows,TaskColumns,TaskSolutionRow,TaskSolutionColumn,TaskEnableEnimation,TaskComplexityScore,ParticipantId,ParticipantName,WindowWidth,WindowHeight,DateTime,Duration,NrOfClicks");

            foreach (var item in items)
            {
                sb.AppendLine(string.Join(",", new[]
                {
                    EscapeCsv(item.ResearcherFirstName),
                    EscapeCsv(item.ResearcherLastName),
                    EscapeCsv(item.ExperimentTitle),
                    EscapeCsv(item.ExperimentDescription),
                    EscapeCsv(item.ExperimentDebriefingDescription),
                    item.TaskId.ToString(),
                    EscapeCsv(item.TaskNr),
                    EscapeCsv(item.TaskDescription),
                    item.TaskRows.ToString(),
                    item.TaskColumns.ToString(),
                    item.TaskSolutionRow.ToString(),
                    item.TaskSolutionColumn.ToString(),
                    item.TaskEnableEnimation.ToString(),
                    item.TaskComplexityScore.ToString("F2", CultureInfo.InvariantCulture),
                    item.ParticipantId.ToString(),
                    EscapeCsv(item.ParticipantName),
                    item.WindowWidth.ToString(CultureInfo.InvariantCulture),
                    item.WindowHeight.ToString(CultureInfo.InvariantCulture),
                    item.DateTime.ToString("s", CultureInfo.InvariantCulture),
                    item.Duration.TotalSeconds.ToString("F2", CultureInfo.InvariantCulture),
                    item.NrOfClicks.ToString()
        }));
            }

            // Save file to disk
            var path = Path.Combine(outputFolder, fileName);
            return fileDirectoryManager.SaveCsvToDisk(path, sb.ToString());
        }

        // Escape commas and quotes
        private string EscapeCsv(string? value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
                return $"\"{value.Replace("\"", "\"\"")}\"";
            return value;
        }

        public string GetOutputFolder(string folderName)
        {
            var output = dataTransferService.GetExperimentFolderPath(localAppSettings.GetOutputFolder());
            var chartsOutput = Path.Combine(output, folderName);
            var result = fileDirectoryManager.EnsureDirectoryCreated(chartsOutput);
            return chartsOutput;
        }
    }
}
