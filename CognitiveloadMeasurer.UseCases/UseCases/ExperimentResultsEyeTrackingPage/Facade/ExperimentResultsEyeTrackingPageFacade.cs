using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsEyeTrackingPage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Progress;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;
using CognitiveLoadMeasurer.UseCases.Visualizations.Processor;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsEyeTrackingPage.Facade
{
    public class ExperimentResultsEyeTrackingPageFacade: IExperimentResultsEyeTrackingPageFacade
    {
        private readonly IBuildVisualizationSelectionsUseCase buildVisualizationSelectionsUseCase;
        private readonly ICreateAggregatedGaussianHeatmapVisualizationJobUseCase createAggregatedGaussianHeatmapVisualizationJobUseCase;
        private readonly ISaveVisualizationSelectionsUseCase saveVisualizationSelectionsUseCase;
        private readonly ICreateVisualizationsUseCase createVisualizationsUseCase;
        private readonly IGetExperimentUseCase getExperimentUseCase;
        private readonly IVisualizationBatchProcessor visualizationBatchProcessor;

        public ExperimentResultsEyeTrackingPageFacade
        (
            IBuildVisualizationSelectionsUseCase buildVisualizationSelectionsUseCase,
           ICreateAggregatedGaussianHeatmapVisualizationJobUseCase createAggregatedGaussianHeatmapVisualizationJobUseCase,
           ISaveVisualizationSelectionsUseCase saveVisualizationSelectionsUseCase,
           ICreateVisualizationsUseCase createVisualizationsUseCase,
           IGetExperimentUseCase getExperimentUseCase,
           IVisualizationBatchProcessor visualizationBatchProcessor
        )
        {
            this.buildVisualizationSelectionsUseCase=buildVisualizationSelectionsUseCase;
            this.createAggregatedGaussianHeatmapVisualizationJobUseCase=createAggregatedGaussianHeatmapVisualizationJobUseCase;
            this.saveVisualizationSelectionsUseCase=saveVisualizationSelectionsUseCase;
            this.createVisualizationsUseCase=createVisualizationsUseCase;
            this.getExperimentUseCase=getExperimentUseCase;
            this.visualizationBatchProcessor=visualizationBatchProcessor;
        }

        public async Task<OperationResult<ExperimentDto>> GetExperimentDtoAsync(Guid expId)
        {
            return await getExperimentUseCase.ExecuteAsync(expId);
        }

        public async Task<List<VisualizationSelectionDto>> GetSelectedVisualizationsAsync()
        {
            return await buildVisualizationSelectionsUseCase.ExecuteAsync();
        }

        public void SaveVisualizationSelections(List<VisualizationSelectionDto> visualizationSelectionDtos)
        {
            saveVisualizationSelectionsUseCase.Execute(visualizationSelectionDtos);
        }

        public async Task<OperationResult<List<VisualizationJob>>> BuildVisualizationJobsAsync(ExperimentDto ExperimentDto, List<VisualizationSelectionDto> visualizationSelectionDtos)
        {
            return await createVisualizationsUseCase.BuildJobsAsync(ExperimentDto, visualizationSelectionDtos);
        }

        public async Task<OperationResult<List<VisualizationJob>>> BuildAggregatedHeatmapVisualizationJobsAsync(ExperimentDto ExperimentDto)
        {
            return await createAggregatedGaussianHeatmapVisualizationJobUseCase.ExecuteAsync(ExperimentDto);
        }


        public event Action<VisualizationProgressReport> VisualizationProgressUpdated
        {
            add => visualizationBatchProcessor.ProgressUpdated += value;
            remove => visualizationBatchProcessor.ProgressUpdated -= value;
        }

        public async Task<List<OperationResult>> ExecuteVisualizationBatchAsync(List<VisualizationJob> jobs)
        {
            return await visualizationBatchProcessor.ExecuteAsync(jobs);
        }

    }
}
