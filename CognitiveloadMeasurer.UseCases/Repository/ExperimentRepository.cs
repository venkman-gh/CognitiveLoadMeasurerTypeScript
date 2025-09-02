using CognitiveLoadMeasurer.Domain.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CognitiveLoadMeasurer.UseCases.Repository
{
    public class ExperimentRepository : IExperimentRepository
    {
        private readonly IRepository<Experiment> repository;
        private readonly IExperimentFactory experimentFactory;
        private readonly IExperimentDtoFactory experimentDtoFactory;

        public ExperimentRepository(
            IRepository<Experiment> repository,
            IExperimentFactory experimentFactory,
            IExperimentDtoFactory experimentDtoFactory)
        {
            this.repository = repository;
            this.experimentFactory = experimentFactory;
            this.experimentDtoFactory = experimentDtoFactory;
        }

    
        public async Task<OperationResult<List<Experiment>>> GetAllBasicAsync(Guid researcherId, bool trackChanges = false)
        {
            try
            {
                var query = repository.GetAll().Where(e => e.CreatedBy == researcherId);

                if (!trackChanges)
                    query = query.AsNoTracking();

                var experiments = await query.ToListAsync();
                return OperationResult<List<Experiment>>.SuccessResult(experiments);
            }
            catch (Exception ex)
            {
                return OperationResult<List<Experiment>>.FailureResult($"Error fetching experiments: {ex.Message}");
            }
        }


        public async Task<OperationResult<List<Experiment>>> GetAllWithCoreRelationsAsync(Guid researcherId, bool trackChanges = false)
        {
            try
            {
                IQueryable<Experiment> query = repository.GetAll()
                    .Where(e => e.CreatedBy == researcherId)
                    .Include(e => e.Creator)
                    .Include(e => e.ExperimentTasks)
                    .Include(e => e.ParticipantsInExperiment);

                if (!trackChanges)
                    query = query.AsNoTracking();

                var experiments = await query.ToListAsync();
                return OperationResult<List<Experiment>>.SuccessResult(experiments);
            }
            catch (Exception ex)
            {
                return OperationResult<List<Experiment>>.FailureResult($"Error fetching experiments: {ex.Message}");
            }
        }

        public async Task<OperationResult<List<Experiment>>> GetAllFullAsync(Guid researcherId, bool trackChanges = false)
        {
            try
            {
                IQueryable<Experiment> query = repository.GetAll()
                    .Where(e => e.CreatedBy == researcherId)
                    .Include(e => e.ExperimentTasks)
                        .ThenInclude(et => et.TaskConfiguration)
                            .ThenInclude(tc => tc.TaskConfigurationShapeImages)
                                .ThenInclude(tcsi => tcsi.ShapeImage)
                    .Include(e => e.ExperimentTasks)
                        .ThenInclude(et => et.TaskConfiguration)
                            .ThenInclude(tc => tc.SolutionShapeImage)
                    .Include(e => e.ParticipantsInExperiment)
                        .ThenInclude(pe => pe.Participant)
                    .Include(e => e.ParticipantsInExperiment)
                        .ThenInclude(pe => pe.ParticipantTasks);

                if (!trackChanges)
                    query = query.AsNoTracking();

                var experiments = await query.ToListAsync();
                return OperationResult<List<Experiment>>.SuccessResult(experiments);
            }
            catch (Exception ex)
            {
                return OperationResult<List<Experiment>>.FailureResult($"Error fetching experiments: {ex.Message}");
            }
        }


        public async Task<OperationResult<Experiment>> GetByIdBasicAsync(Guid id, bool trackChanges = false)
        {
            try
            {
                var query = repository.GetAll().Where(e => e.Id == id);
                if (!trackChanges)
                    query = query.AsNoTracking();

                var experiment = await query.FirstOrDefaultAsync();
                return experiment == null
                    ? OperationResult<Experiment>.FailureResult("Experiment not found.")
                    : OperationResult<Experiment>.SuccessResult(experiment);
            }
            catch (Exception ex)
            {
                return OperationResult<Experiment>.FailureResult($"Error fetching experiment: {ex.Message}");
            }
        }


        public async Task<OperationResult<Experiment>> GetByIdWithCoreRelationsAsync(Guid id, bool trackChanges = false)
        {
            try
            {
                IQueryable<Experiment> query = repository.GetAll()
                    .Where(e => e.Id == id)
                    .Include(e => e.Creator)
                    .Include(e => e.ExperimentTasks)
                    .Include(e => e.ParticipantsInExperiment);

                if (!trackChanges)
                    query = query.AsNoTracking();

                var experiment = await query.FirstOrDefaultAsync();
                return experiment == null
                    ? OperationResult<Experiment>.FailureResult("Experiment not found.")
                    : OperationResult<Experiment>.SuccessResult(experiment);
            }
            catch (Exception ex)
            {
                return OperationResult<Experiment>.FailureResult($"Error fetching experiment: {ex.Message}");
            }
        }


        public async Task<OperationResult<Experiment>> GetByIdFullAsync(Guid id, bool trackChanges = false)
        {
            try
            {
                IQueryable<Experiment> query = repository.GetAll()
                    .Where(e => e.Id == id)
                    .Include(e => e.ExperimentTasks)
                        .ThenInclude(et => et.TaskConfiguration)
                            .ThenInclude(tc => tc.TaskConfigurationShapeImages)
                                .ThenInclude(tcsi => tcsi.ShapeImage)
                    .Include(e => e.ExperimentTasks)
                        .ThenInclude(et => et.TaskConfiguration)
                            .ThenInclude(tc => tc.SolutionShapeImage)
                    .Include(e => e.ParticipantsInExperiment)
                        .ThenInclude(pe => pe.Participant)
                    .Include(e => e.ParticipantsInExperiment)
                        .ThenInclude(pe => pe.ParticipantTasks);

                if (!trackChanges)
                    query = query.AsNoTracking();

                var experiment = await query.FirstOrDefaultAsync();
                return experiment == null
                    ? OperationResult<Experiment>.FailureResult("Experiment not found.")
                    : OperationResult<Experiment>.SuccessResult(experiment);
            }
            catch (Exception ex)
            {
                return OperationResult<Experiment>.FailureResult($"Error fetching experiment: {ex.Message}");
            }
        }


        public async Task<OperationResult<ExperimentDto>> GetExperimentWithExperimentTasksAsync(Guid expId)
        {
            var result = await GetByIdWithCoreRelationsAsync(expId);
            if (!result.Success)
                return OperationResult<ExperimentDto>.FailureResult(result.Message);

            var experiment = result.Data;
            var dto = experimentDtoFactory.CreateCore(experiment);

            return OperationResult<ExperimentDto>.SuccessResult(dto);
        }

        public async Task<OperationResult<Experiment>> SaveAsync(ExperimentDto dto)
        {
            try
            {
                var experiment = experimentFactory.Create(
                    dto.ExperimentId,
                    dto.Title,
                    dto.Description,
                    dto.DebriefingDescription,
                    dto.GridComplexityBaselineSize,
                    dto.CreatedBy,
                    new List<ExperimentTask>(),
                    new List<ParticipantExperiment>()
                );

                var result = await repository.CreateAsync(experiment);
                return OperationResult<Experiment>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return OperationResult<Experiment>.FailureResult("Error saving experiment: " + ex.Message);
            }
        }

        public async Task<OperationResult> UpdateAsync(ExperimentDto dto)
        {
            try
            {
                var result = await GetByIdBasicAsync(dto.ExperimentId, trackChanges: true);
                if (!result.Success)
                    return OperationResult.FailureResult(result.Message);

                var existingExperiment = result.Data;
                existingExperiment.Title = dto.Title;
                existingExperiment.Description = dto.Description;
                existingExperiment.DebriefingDescription = dto.DebriefingDescription;
                existingExperiment.GridComplexityBaselineSize = dto.GridComplexityBaselineSize;
                existingExperiment.IsCompleted = dto.IsCompleted;
                existingExperiment.RandomizeTasks = dto.RandomizeTasks;

                var updateSuccess = await repository.UpdateAsync(existingExperiment);
                return updateSuccess
                    ? OperationResult.SuccessResult("Experiment updated successfully.")
                    : OperationResult.FailureResult("Failed to update experiment.");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult("Error updating experiment: " + ex.Message);
            }
        }

        public async Task<OperationResult> DeleteAsync(Guid expId)
        {
            try
            {
                var experiment = await repository.GetSingleAsync(expId);
                if (experiment == null)
                {
                    return OperationResult.FailureResult($"Experiment with ID {expId} was not found.");
                }

                var result = await repository.DeleteAsync(experiment);
                return result
                    ? OperationResult.SuccessResult("Experiment deleted successfully.")
                    : OperationResult.FailureResult("Failed to delete experiment.");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult("Error deleting experiment: " + ex.Message);
            }
        }

   
    }
}
