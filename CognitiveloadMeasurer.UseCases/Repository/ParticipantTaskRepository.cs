using CognitiveLoadMeasurer.UseCases.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;
using Microsoft.EntityFrameworkCore;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.Domain.Interfaces;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;


namespace CognitiveLoadMeasurer.UseCases.Repository
{
    public class ParticipantTaskRepository : IParticipantTaskRepository
    {
        private readonly IRepository<ParticipantTask> repository;
        private readonly IParticipantTaskDtoFactory participantTaskDtoFactory;
        private readonly IParticipantTaskFactory participantTaskFactory;
        private readonly IParticipantExperimentRepository participantExperimentRepository;

        public ParticipantTaskRepository(
            IRepository<ParticipantTask> repository,
            IParticipantTaskDtoFactory participantTaskDtoFactory,
            IParticipantTaskFactory participantTaskFactory,
            IParticipantExperimentRepository participantExperimentRepository
            )
        {
            this.repository = repository;
            this.participantTaskDtoFactory = participantTaskDtoFactory;
            this.participantTaskFactory = participantTaskFactory;
            this.participantExperimentRepository=participantExperimentRepository;
        }

        public async Task<OperationResult> AnyByParticipantExperimentIdAsync(Guid expId)
        {
            try
            {
                var partInExp = await participantExperimentRepository.GetByExperimentIdAsync(expId);

                foreach (var pExp in partInExp.Data)
                {
                    var exists = await repository.GetAll()
                        .AnyAsync(pe => pe.ParticipantExperimentId == pExp.Id);
                    if (exists)
                        return OperationResult.SuccessResult(); // early exit on first match
                }

                return OperationResult.FailureResult("No ParticipantTask data found");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"Error checking ParticipantTasks: {ex.Message}");
            }
        }


        public async Task<OperationResult<List<ParticipantTaskDto>>> GetByExperimentIdAsync(Guid expId)
        {
            try
            {
                var partInExp = await participantExperimentRepository.GetByExperimentIdAsync(expId);
                if (!partInExp.Success)
                    return OperationResult<List<ParticipantTaskDto>>.FailureResult(partInExp.Message);

                var allDtos = new List<ParticipantTaskDto>();

                foreach (var pe in partInExp.Data)
                {
                    var dtos = await repository.GetAll()
                        .Where(pt => pt.ParticipantExperimentId == pe.Id)
                        .Select(pt =>
                            participantTaskDtoFactory.Create(
                                pt.Id,
                                pt.WindowWidth,
                                pt.WindowHeight,
                                pt.Duration,
                                pt.NrOfClicks,
                                pt.DateTime,
                                pt.ParticipantId,
                                pt.ParticipantExperimentId,
                                pt.TaskConfigurationId,
                                pt.ParticipantTaskRecordedDataId
                            )
                        )
                        .ToListAsync();

                    allDtos.AddRange(dtos);
                }

                return OperationResult<List<ParticipantTaskDto>>.SuccessResult(allDtos);
            }
            catch (Exception ex)
            {
                return OperationResult<List<ParticipantTaskDto>>.FailureResult($"Error checking ParticipantTasks: {ex.Message}");
            }
        }



        public async Task<OperationResult<List<ParticipantTask>>> GetAllAsync()
        {
            try
            {
                var result = await repository.GetAll()
                    .Include(pt => pt.TaskConfiguration)
                    .Include(pt => pt.ParticipantExperiment)
                        .ThenInclude(pe => pe.Participant)
                    .AsNoTracking()
                    .ToListAsync();

                return OperationResult<List<ParticipantTask>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return OperationResult<List<ParticipantTask>>.FailureResult($"Error retrieving participant tasks: {ex.Message}");
            }
        }

        public async Task<OperationResult<ParticipantTask>> GetByIdAsync(Guid id, bool trackChanges = true)
        {
            try
            {
                IQueryable<ParticipantTask> query = repository.GetAll()
                    .Include(pt => pt.TaskConfiguration)
                    .Include(pt => pt.ParticipantExperiment)
                        .ThenInclude(pe => pe.Participant);

                if (!trackChanges)
                {
                    query = query.AsNoTracking();
                }

                var result = await query.FirstOrDefaultAsync(pt => pt.Id == id);
                if (result == null)
                    return OperationResult<ParticipantTask>.FailureResult($"Participant task with ID {id} was not found.");

                return OperationResult<ParticipantTask>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return OperationResult<ParticipantTask>.FailureResult($"Error retrieving participant task: {ex.Message}");
            }
        }

        public async Task<OperationResult<ParticipantTaskDto>> GetParticipantTaskAsync(Guid id)
        {
            try
            {
                var pt = await repository.GetAll()
                    .Include(p => p.ParticipantExperiment)
                        .ThenInclude(pe => pe.Participant)
                    .Include(p => p.TaskConfiguration)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (pt == null)
                {
                    return OperationResult<ParticipantTaskDto>.FailureResult($"Participant task with ID {id} was not found.");
                }

                var dto = participantTaskDtoFactory.Create(
                    pt.Id,
                    pt.WindowWidth,
                    pt.WindowHeight,
                    pt.Duration,
                    pt.NrOfClicks,
                    pt.DateTime,
                    pt.ParticipantId,
                    pt.ParticipantExperimentId,
                    pt.TaskConfigurationId,
                    pt.ParticipantTaskRecordedDataId);

                return OperationResult<ParticipantTaskDto>.SuccessResult(dto);
            }
            catch (Exception ex)
            {
                return OperationResult<ParticipantTaskDto>.FailureResult($"Error retrieving participant task: {ex.Message}");
            }
        }

        public async Task<OperationResult<ParticipantTask>> SaveAsync(ParticipantTaskDto dto)
        {
            if (dto == null)
                return OperationResult<ParticipantTask>.FailureResult("DTO cannot be null.");

            try
            {
                var entity = participantTaskFactory.Create(
                    dto.ParticipantTaskDtoId,
                    dto.WindowWidth,
                    dto.WindowHeight,
                    dto.Duration,
                    dto.NrOfClicks,
                    dto.RelativeTime,
                    dto.DateTime,
                    dto.ParticipantDtoId,
                    dto.ParticipantExperimentDtoId,
                    dto.TaskConfigurationDtoId,
                    dto.ParticipantTaskRecordedDataDtoId);

                var created = await repository.CreateAsync(entity);
                return OperationResult<ParticipantTask>.SuccessResult(created);
            }
            catch (Exception ex)
            {
                return OperationResult<ParticipantTask>.FailureResult($"Error saving participant task: {ex.Message}");
            }
        }

        public async Task<OperationResult> UpdateAsync(ParticipantTaskDto dto)
        {
            if (dto == null)
                return OperationResult.FailureResult("DTO cannot be null.");

            try
            {
                var existing = await repository.GetSingleAsync(dto.ParticipantTaskDtoId);
                if (existing == null)
                    return OperationResult.FailureResult($"Participant task with ID {dto.ParticipantTaskDtoId} was not found.");

                existing.WindowWidth = dto.WindowWidth;
                existing.WindowHeight = dto.WindowHeight;
                existing.DateTime = dto.DateTime;
                existing.Duration = dto.Duration;
                existing.TaskConfigurationId = dto.TaskConfigurationDtoId;

                var result = await repository.UpdateAsync(existing);
                return result
                    ? OperationResult.SuccessResult()
                    : OperationResult.FailureResult("Failed to update participant task.");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"Error updating participant task: {ex.Message}");
            }
        }

        public async Task<OperationResult> DeleteAsync(Guid id)
        {
            try
            {
                var existing = await repository.GetSingleAsync(id);
                if (existing == null)
                    return OperationResult.FailureResult($"Participant task with ID {id} was not found.");

                var result = await repository.DeleteAsync(existing);
                return result
                    ? OperationResult.SuccessResult()
                    : OperationResult.FailureResult($"Failed to delete participant task with ID {id}");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"Error deleting participant task: {ex.Message}");
            }
        }


    }


}
