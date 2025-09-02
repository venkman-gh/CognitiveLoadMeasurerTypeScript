using CognitiveloadMeasurer.UseCases.UseCases.ExperimentDetailPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.ExperimentDetailPage.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPage.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.ExperimentDetailPage.Facade
{
    public class ExperimentDetailPageFacade: IExperimentDetailPageFacade
    {
        private readonly IGetExperimentUseCase getExperimentUseCase;
        private readonly IDataTransferService dataTransferService;
        private readonly IGetResearcherUseCase getResearcherUseCase;
        private readonly IGetTaskConfigurationUseCase getTaskConfigurationUseCase;
        private readonly IUpdateExperimentUseCase updateExperimentUseCase;
        private readonly IDeleteTaskConfigurationUseCase deleteTaskConfigurationUseCase;
        private readonly IExperimentRepository experimentRepository;
        private readonly ISaveOrUpdateTaskConfigurationUseCase saveOrUpdateTaskConfigurationUseCase;
        private readonly IGetTasksInExperimentUseCase getTasksInExperimentUseCase;
        private readonly IParticipantTaskRepository participantTaskRepository;
        private readonly ICloneTaskConfigurationUseCase cloneTaskConfigurationUseCase;

        public ExperimentDetailPageFacade(
            IGetExperimentUseCase getExperimentUseCase,
            IDataTransferService dataTransferService,
            IGetResearcherUseCase getResearcherUseCase,
            IGetTaskConfigurationUseCase getTaskConfigurationUseCase,
            IUpdateExperimentUseCase updateExperimentUseCase,
            IDeleteTaskConfigurationUseCase deleteTaskConfigurationUseCase,
            IExperimentRepository experimentRepository,
            ISaveOrUpdateTaskConfigurationUseCase saveOrUpdateTaskConfigurationUseCase,
            IGetTasksInExperimentUseCase getTasksInExperimentUseCase,
            IParticipantTaskRepository participantTaskRepository,
            ICloneTaskConfigurationUseCase cloneTaskConfigurationUseCase
            )
        {
            this.getExperimentUseCase=getExperimentUseCase;
            this.dataTransferService=dataTransferService;
            this.getResearcherUseCase=getResearcherUseCase;
            this.getTaskConfigurationUseCase=getTaskConfigurationUseCase;
            this.updateExperimentUseCase=updateExperimentUseCase;
            this.deleteTaskConfigurationUseCase=deleteTaskConfigurationUseCase;
            this.experimentRepository=experimentRepository;
            this.saveOrUpdateTaskConfigurationUseCase=saveOrUpdateTaskConfigurationUseCase;
            this.getTasksInExperimentUseCase=getTasksInExperimentUseCase;
            this.participantTaskRepository=participantTaskRepository;
            this.cloneTaskConfigurationUseCase=cloneTaskConfigurationUseCase;
        }

        public void SetExperimentTitleForFolder(string title)
        {
            dataTransferService.DirExp = title;

        }
        public async Task<OperationResult<ExperimentDto>> GetExperimentDtoAsync(Guid expId)
        {
            return await getExperimentUseCase.ExecuteAsync(expId);
        }


        public async Task<OperationResult<List<ExperimentTaskDto>>> GetTasksInExperimentAsync(Guid expId, bool includeTaskConfiguration)
        {
            return await getTasksInExperimentUseCase.ExecuteAsync(expId, includeTaskConfiguration);
        }

        public async Task<OperationResult<ResearcherDto>> GetResearcherDtoAsync(Guid id)
        {
            return await getResearcherUseCase.ExecuteAsync(id);
        }

        public async Task<OperationResult<TaskConfigurationDto>> GetTaskConfigurationAsync(Guid id)
        {
            return await getTaskConfigurationUseCase.ExecuteAsync(id);
        }

        public async Task<OperationResult> UpdateExperimentAsync(ExperimentDto expDto)
        {
            return await updateExperimentUseCase.ExecuteAsync(expDto);
        }

        public async Task<OperationResult> DeleteTaskConfigurationAsync(Guid taskId)
        {
            return await deleteTaskConfigurationUseCase.ExecuteAsync(taskId);
        }

        public async Task<OperationResult> UpdateExperimentDtoAsync(ExperimentDto experimentDto)
        {
            return await experimentRepository.UpdateAsync(experimentDto);
        }

        public async Task<OperationResult> SaveTaskConfigurationAsync(ExperimentDto expDto, TaskConfigurationDto taskConfigurationDto)
        {
            return await saveOrUpdateTaskConfigurationUseCase.SaveTaskConfigurationAsync(expDto, taskConfigurationDto);
        }

        public async Task<OperationResult> UpdateTaskConfigurationAsync(TaskConfigurationDto taskConfigurationDto)
        {
            return await saveOrUpdateTaskConfigurationUseCase.UpdateTaskConfigurationAsync(taskConfigurationDto);
        }

        public async Task<OperationResult> AnyParticipantTaskResultsPresentAsync(Guid expId)
        {
            return await participantTaskRepository.AnyByParticipantExperimentIdAsync(expId);
        }

        public async Task<OperationResult<TaskConfigurationDto>> CloneTaskConfigurationAsync(TaskConfigurationDto tDto)
        {
            return await cloneTaskConfigurationUseCase.ExecuteAsync(tDto);
        }
    }
}
