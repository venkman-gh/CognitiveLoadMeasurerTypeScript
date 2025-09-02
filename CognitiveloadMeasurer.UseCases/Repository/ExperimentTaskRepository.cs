using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.Domain.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace CognitiveLoadMeasurer.UseCases.Repository
{
    public class ExperimentTaskRepository : IExperimentTaskRepository
    {
        private readonly IRepository<ExperimentTask> repository;
        private readonly IExperimentTaskFactory experimentTaskFactory;
        private readonly IExperimentTaskDtoFactory experimentTaskDtoFactory;

        public ExperimentTaskRepository(
            IRepository<ExperimentTask> repository,
            IExperimentTaskFactory experimentTaskFactory,
            IExperimentTaskDtoFactory experimentTaskDtoFactory)
        {
            this.repository = repository;
            this.experimentTaskFactory = experimentTaskFactory;
            this.experimentTaskDtoFactory = experimentTaskDtoFactory;
        }

        public async Task<OperationResult<List<ExperimentTask>>> GetAllAsync()
        {
            try
            {
                var result = await repository.GetAll()
                    .Include(et => et.TaskConfiguration)
                    .AsNoTracking()
                    .ToListAsync();

                return OperationResult<List<ExperimentTask>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return OperationResult<List<ExperimentTask>>.FailureResult($"An error occurred while retrieving experiment tasks: {ex.Message}");
            }
        }

        public async Task<OperationResult<List<ExperimentTaskDto>>> GetByExperimentIdAsync(Guid expId, bool includeTaskConfiguration = false)
        {
            try
            {
                var query = repository.GetAll().Where(et => et.ExperimentId == expId);

                if (includeTaskConfiguration)
                {
                    query = query
                        .Include(et => et.TaskConfiguration)
                            .ThenInclude(tc => tc.TaskConfigurationShapeImages)
                                .ThenInclude(tcsi => tcsi.ShapeImage)
                        .Include(et => et.TaskConfiguration)
                            .ThenInclude(tc => tc.SolutionShapeImage);
                }

                var tasks = await query.AsNoTracking().ToListAsync();

                var dtos = tasks.Select(et =>
                    includeTaskConfiguration
                        ? experimentTaskDtoFactory.CreateWithTaskConfiguration(et.Id, et.ExperimentId, et.TaskConfigurationId, et.TaskConfiguration)
                        : experimentTaskDtoFactory.CreateBasic(et.Id, et.ExperimentId, et.TaskConfigurationId)
                ).ToList();

                return OperationResult<List<ExperimentTaskDto>>.SuccessResult(dtos);
            }
            catch (Exception ex)
            {
                return OperationResult<List<ExperimentTaskDto>>.FailureResult($"Failed to load tasks in experiment: {ex.Message}");
            }
        }

        public async Task<OperationResult<ExperimentTask>> GetByIdAsync(Guid id, bool trackChanges = true)
        {
            try
            {
                IQueryable<ExperimentTask> query = repository.GetAll()
                    .Include(x => x.TaskConfiguration)
                    .Include(x => x.Experiment);

                if (!trackChanges)
                    query = query.AsNoTracking();

                var result = await query.FirstOrDefaultAsync(x => x.Id == id);

                return result != null
                    ? OperationResult<ExperimentTask>.SuccessResult(result)
                    : OperationResult<ExperimentTask>.FailureResult($"ExperimentTask with ID {id} not found.");
            }
            catch (Exception ex)
            {
                return OperationResult<ExperimentTask>.FailureResult($"An error occurred while retrieving the experiment task: {ex.Message}");
            }
        }

        public async Task<OperationResult<ExperimentTaskDto>> GetExperimentTaskAsync(Guid id, bool loadTaskConfiguration = false)
        {
            try
            {
                var query = repository.GetAll().Where(et => et.Id == id);

                if (loadTaskConfiguration)
                {
                    query = query
                        .Include(et => et.TaskConfiguration)
                            .ThenInclude(tc => tc.TaskConfigurationShapeImages)
                                .ThenInclude(tcsi => tcsi.ShapeImage)
                        .Include(et => et.TaskConfiguration)
                            .ThenInclude(tc => tc.SolutionShapeImage);
                }

                var experimentTask = await query.FirstOrDefaultAsync();

                if (experimentTask == null)
                {
                    return OperationResult<ExperimentTaskDto>.FailureResult($"ExperimentTask with ID {id} was not found.");
                }

                var dto = loadTaskConfiguration
                    ? experimentTaskDtoFactory.CreateWithTaskConfiguration(experimentTask.Id, experimentTask.ExperimentId, experimentTask.TaskConfigurationId, experimentTask.TaskConfiguration)
                    : experimentTaskDtoFactory.CreateBasic(experimentTask.Id, experimentTask.ExperimentId, experimentTask.TaskConfigurationId);

                return OperationResult<ExperimentTaskDto>.SuccessResult(dto);
            }
            catch (Exception ex)
            {
                return OperationResult<ExperimentTaskDto>.FailureResult($"An error occurred while retrieving the experiment task with ID {id}: {ex.Message}");
            }
        }

        public async Task<OperationResult<ExperimentTask>> SaveAsync(ExperimentTaskDto dto)
        {
            if (dto == null)
                return OperationResult<ExperimentTask>.FailureResult("ExperimentTask DTO cannot be null.");

            try
            {
                var entity = experimentTaskFactory.Create(dto.ExperimentTaskId, dto.ExperimentId, dto.TaskConfigurationId);
                var saved = await repository.CreateAsync(entity);
                return OperationResult<ExperimentTask>.SuccessResult(saved);
            }
            catch (Exception ex)
            {
                return OperationResult<ExperimentTask>.FailureResult($"An error occurred while saving the experiment task: {ex.Message}");
            }
        }

        public async Task<OperationResult> UpdateAsync(ExperimentTaskDto dto)
        {
            if (dto == null)
                return OperationResult.FailureResult("ExperimentTask DTO cannot be null.");

            try
            {
                var existingEntity = await repository.GetSingleAsync(dto.ExperimentTaskId);
                if (existingEntity == null)
                {
                    return OperationResult.FailureResult($"Experiment task with ID {dto.ExperimentTaskId} was not found.");
                }

                existingEntity.TaskConfigurationId = dto.TaskConfigurationId;
                var result = await repository.UpdateAsync(existingEntity);

                return result
                    ? OperationResult.SuccessResult()
                    : OperationResult.FailureResult("Update operation failed.");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"An error occurred while updating the experiment task: {ex.Message}");
            }
        }

        public async Task<OperationResult> DeleteAsync(Guid id)
        {
            try
            {
                var existingEntity = await repository.GetSingleAsync(id);
                if (existingEntity == null)
                {
                    return OperationResult.FailureResult($"Experiment task with ID {id} was not found.");
                }

                var result = await repository.DeleteAsync(existingEntity);
                return result
                    ? OperationResult.SuccessResult()
                    : OperationResult.FailureResult("Delete operation failed.");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"An error occurred while deleting the experiment task with ID {id}: {ex.Message}");
            }
        }
    }

}
