using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsEyeTrackingPage.Interfaces;
using CognitiveLoadMeasurer.Domain;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Factories.Interfaces;
using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Progress;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsEyeTrackingPage
{
    public class CreateVisualizationsUseCase : ICreateVisualizationsUseCase
    {
        private readonly IParticipantTaskRecordedDataRepository participantTaskRecordedDataRepository;
        private readonly IFileDirectoryManager fileDirectoryManager;
        private readonly IVisualizationFactory visualizationFactory;

        public CreateVisualizationsUseCase(
            IParticipantTaskRecordedDataRepository participantTaskRecordedDataRepository,
            IFileDirectoryManager fileDirectoryManager,
            IVisualizationFactory visualizationFactory
            )
        {
            this.participantTaskRecordedDataRepository = participantTaskRecordedDataRepository;
            this.fileDirectoryManager = fileDirectoryManager;
            this.visualizationFactory=visualizationFactory;
        }

      


        public async Task<OperationResult<List<VisualizationJob>>> BuildJobsAsync(ExperimentDto experimentDto, List<VisualizationSelectionDto> visualizationSelectionDtos)
        {
            var participantIds = experimentDto.ParticipantsInExperimentDto.Select(p => p.ParticipantDtoId).ToList();
            var ptRecDataResult = await participantTaskRecordedDataRepository.GetByParticipantIdsAsync(participantIds);
            if (!ptRecDataResult.Success)
                return OperationResult<List<VisualizationJob>>.FailureResult(ptRecDataResult.Message);


            var jobs = new List<VisualizationJob>();

            foreach (var selected in visualizationSelectionDtos.Where(v => v.IsSelected))
            {
                foreach (var task in ptRecDataResult.Data)
                {
                    var vis = visualizationFactory.Create(
                        selected.VisualizationDto.VisualizationDtoId,
                        selected.VisualizationDto.Name,
                        selected.VisualizationDto.Description,
                        selected.VisualizationDto.VisualizationType);

                    var outputFolder = fileDirectoryManager.GetFolderPath(task.ScreenshotFilePath);
                    var fileName = $"{task.ParticipantTaskId}_{vis.Name}";

                    var context = new GazeVisualizationContext
                    {
                        Visualization = vis,
                        ScreenshotPath = task.ScreenshotFilePath,
                        InputDataPathGaze = task.GazeDataFilePath,
                        InputDataPathScanpath = task.GazeToolkitOutputFilePath,
                        OutputFolder = outputFolder,
                        FileName = fileName,
                        Extension = CoreConstants.ImageExtension.ToString()
                    };

                    jobs.Add(new VisualizationJob
                    {
                        Context = context,
                        OutputFolder = outputFolder,
                        FileName = fileName
                    });

                }
            }
            return OperationResult<List<VisualizationJob>>.SuccessResult(jobs);
        }


    }
}
