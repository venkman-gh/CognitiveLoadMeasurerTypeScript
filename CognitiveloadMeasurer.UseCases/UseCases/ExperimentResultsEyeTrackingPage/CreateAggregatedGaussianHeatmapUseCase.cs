using CognitiveLoadMeasurer.Domain;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Progress;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Repository.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsEyeTrackingPage
{
    public class CreateAggregatedGaussianHeatmapVisualizationJobUseCase: ICreateAggregatedGaussianHeatmapVisualizationJobUseCase
    {
        private readonly IParticipantTaskRecordedDataRepository participantTaskRecordedDataRepository;
        private readonly IVisualizationRepository visualizationRepository;
        private readonly ILocalAppSettings localAppSettings;
        private readonly IDataTransferService dataTransferService;

        public CreateAggregatedGaussianHeatmapVisualizationJobUseCase(
            IParticipantTaskRecordedDataRepository participantTaskRecordedDataRepository,
            IVisualizationRepository visualizationRepository,
            ILocalAppSettings localAppSettings,
            IDataTransferService dataTransferService
            )
        {
            this.participantTaskRecordedDataRepository=participantTaskRecordedDataRepository;
            this.visualizationRepository=visualizationRepository;
            this.localAppSettings=localAppSettings;
            this.dataTransferService=dataTransferService;
        }

        public async Task<OperationResult<List<VisualizationJob>>> ExecuteAsync(ExperimentDto experimentDto)
        {
            var vis = (await visualizationRepository.GetAllAsync())
            .Where(v => v.VisualizationType == VisualizationType.GazeHeatmap).FirstOrDefault();
                
            var participantIds = experimentDto.ParticipantsInExperimentDto.Select(p => p.ParticipantDtoId).ToList();
            var ptRecDataResult = await participantTaskRecordedDataRepository.GetByParticipantIdsAsync(participantIds);
            if (!ptRecDataResult.Success)
                return OperationResult<List<VisualizationJob>>.FailureResult(ptRecDataResult.Message);

            var groupedByTask = ptRecDataResult.Data.GroupBy(r => r.ParticipantTask.TaskConfigurationId);
            var jobs = new List<VisualizationJob>();

            foreach (var group in groupedByTask)
            {
                var firstRecord = group.First(); // assuming all have same screenshot + screen size
                var screenWidth = firstRecord.ParticipantTask.WindowWidth;
                var screenHeight = firstRecord.ParticipantTask.WindowHeight;
                var outputFolder = dataTransferService.GetExperimentFolderPath(localAppSettings.GetOutputFolder());
                var fileName = $"Aggregated_{vis.Name}_{group.Key}"; // includes TaskConfigurationId
                var aggregatedContext = new AggregatedGazeVisualizationContext
                {
                    InputDataPathsGaze = group.Select(r => r.GazeDataFilePath).ToList(),
                    ScreenshotPath = firstRecord.ScreenshotFilePath,
                    OutputFolder = outputFolder,
                    FileName = fileName,
                    Extension = CoreConstants.ImageExtension.ToString(),
                    Width = screenWidth,
                    Height = screenHeight,
                    Visualization = vis
                };


                jobs.Add(new VisualizationJob
                {
                    Context = aggregatedContext,
                    OutputFolder = outputFolder,
                    FileName = fileName
                });
            }
            
            return OperationResult<List<VisualizationJob>>.SuccessResult(jobs);
        }

    }
}