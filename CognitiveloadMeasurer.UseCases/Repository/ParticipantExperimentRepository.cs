using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.Domain.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace CognitiveLoadMeasurer.UseCases.Repository
{
    public class ParticipantExperimentRepository : IParticipantExperimentRepository
    {
        private readonly IRepository<ParticipantExperiment> repository;
        private readonly IParticipantExperimentDtoFactory participantExperimentDtoFactory;

        public ParticipantExperimentRepository(
            IRepository<ParticipantExperiment> repository,
            IParticipantExperimentDtoFactory participantExperimentDtoFactory
            )
        {
            this.repository = repository;
            this.participantExperimentDtoFactory = participantExperimentDtoFactory;
        }

        public async Task<OperationResult<List<ParticipantExperiment>>> GetAllAsync()
        {
            try
            {
                var result = await repository.GetAll()
                    .Include(pe => pe.Participant)
                    .Include(pe => pe.Experiment)
                  //  .Include(pe => pe.ParticipantTasks)
                    .AsNoTracking()
                    .ToListAsync();

                return OperationResult<List<ParticipantExperiment>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return OperationResult<List<ParticipantExperiment>>.FailureResult("An error occurred while retrieving participant experiments: " + ex.Message);
            }
        }

        public async Task<OperationResult<List<ParticipantExperiment>>> GetByExperimentIdAsync(Guid expId)
        {
            try
            {
                var list = await repository.GetAll()
                    .Where(pe => pe.ExperimentId == expId)
                    .AsNoTracking()
                    .ToListAsync();

                return OperationResult<List<ParticipantExperiment>>.SuccessResult(list);
            }
            catch (Exception ex)
            {
                return OperationResult<List<ParticipantExperiment>>.FailureResult("Failed to load participants: " + ex.Message);
            }
        }


        public async Task<OperationResult<ParticipantExperiment?>> GetByIdAsync(Guid id, bool trackChanges = false)
        {
            try
            {
                IQueryable<ParticipantExperiment> query = repository.GetAll()
                    .Include(pe => pe.Participant)
                    .Include(pe => pe.Experiment);
                //    .Include(pe => pe.ParticipantTasks);

                if (!trackChanges)
                {
                    query = query.AsNoTracking();
                }

                var result = await query.FirstOrDefaultAsync(pt => pt.Id == id);

                if (result == null)
                {
                    return OperationResult<ParticipantExperiment?>.FailureResult($"ParticipantExperiment with ID {id} was not found.");
                }

                return OperationResult<ParticipantExperiment?>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return OperationResult<ParticipantExperiment?>.FailureResult($"An error occurred while retrieving the participant experiment with ID {id}: {ex.Message}");
            }
        }

        public async Task<OperationResult<ParticipantExperiment?>> GetByIdWithCoreRelationsAsync(Guid id, bool trackChanges = false)
        {
            try
            {
                IQueryable<ParticipantExperiment> query = repository.GetAll()
                    .Include(pe => pe.Participant)
                    .Include(pe => pe.Experiment)
                    .Include(pe => pe.ParticipantTasks);

                if (!trackChanges)
                {
                    query = query.AsNoTracking();
                }

                var result = await query.FirstOrDefaultAsync(pt => pt.Id == id);

                if (result == null)
                {
                    return OperationResult<ParticipantExperiment?>.FailureResult($"ParticipantExperiment with ID {id} was not found.");
                }

                return OperationResult<ParticipantExperiment?>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return OperationResult<ParticipantExperiment?>.FailureResult($"An error occurred while retrieving the participant experiment with ID {id}: {ex.Message}");
            }
        }


        public async Task<OperationResult<ParticipantExperimentDto>> GetParticipantExperimentAsync(Guid id)
        {
            try
            {
                var participantExperiment = await repository.GetAll()
                    .Include(pe => pe.Participant)
                    .Include(pe => pe.Experiment)
                 //   .Include(pe => pe.ParticipantTasks)
                    .FirstOrDefaultAsync(pe => pe.Id == id);

                if (participantExperiment == null)
                {
                    return OperationResult<ParticipantExperimentDto>.FailureResult($"ParticipantExperiment with ID {id} was not found.");
                }

                var dto = participantExperimentDtoFactory.Create(
                    participantExperiment.Id,
                    participantExperiment.ParticipantId,
                    participantExperiment.ExperimentId,
                    participantExperiment.ParticipantTasks);

                return OperationResult<ParticipantExperimentDto>.SuccessResult(dto);
            }
            catch (Exception ex)
            {
                return OperationResult<ParticipantExperimentDto>.FailureResult($"An error occurred while retrieving the participant experiment with ID {id}: {ex.Message}");
            }
        }

        public async Task<OperationResult<ParticipantExperimentDto>> GetParticipantExperimentWithCoreRelationsAsync(Guid id)
        {
            try
            {
                var participantExperiment = await repository.GetAll()
                    .Include(pe => pe.Participant)
                    .Include(pe => pe.Experiment)
                    .Include(pe => pe.ParticipantTasks)
                    .FirstOrDefaultAsync(pe => pe.Id == id);

                if (participantExperiment == null)
                {
                    return OperationResult<ParticipantExperimentDto>.FailureResult($"ParticipantExperiment with ID {id} was not found.");
                }

                var dto = participantExperimentDtoFactory.Create(
                    participantExperiment.Id,
                    participantExperiment.ParticipantId,
                    participantExperiment.ExperimentId,
                    participantExperiment.ParticipantTasks);

                return OperationResult<ParticipantExperimentDto>.SuccessResult(dto);
            }
            catch (Exception ex)
            {
                return OperationResult<ParticipantExperimentDto>.FailureResult($"An error occurred while retrieving the participant experiment with ID {id}: {ex.Message}");
            }
        }
        public async Task<OperationResult<ParticipantExperiment>> SaveAsync(ParticipantExperimentDto dto)
        {
            if (dto == null)
            {
                return OperationResult<ParticipantExperiment>.FailureResult("ParticipantExperiment DTO cannot be null.");
            }

            try
            {
                var entity = new ParticipantExperiment
                {
                    ParticipantId = dto.ParticipantDtoId,
                    ExperimentId = dto.ExperimentDtoId,
                    ParticipantTasks = dto.ParticipantTasksDto.Select(ptDto => new ParticipantTask
                    {
                        Duration = ptDto.Duration,
                        DateTime = ptDto.DateTime,
                        TaskConfigurationId = ptDto.TaskConfigurationDtoId
                    }).ToList()
                };

                var result = await repository.CreateAsync(entity);
                return OperationResult<ParticipantExperiment>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return OperationResult<ParticipantExperiment>.FailureResult($"An error occurred while saving: {ex.Message}");
            }
        }


        public async Task<OperationResult> UpdateAsync(ParticipantExperimentDto dto)
        {
            if (dto == null)
            {
                return OperationResult.FailureResult("ParticipantExperiment DTO cannot be null.");
            }

            try
            {
                var existingEntity = await repository.GetSingleAsync(dto.ParticipantExperimentDtoId);
                if (existingEntity == null)
                {
                    return OperationResult.FailureResult($"Participant experiment with ID {dto.ParticipantExperimentDtoId} was not found.");
                }

                existingEntity.ParticipantId = dto.ParticipantDtoId;
                existingEntity.ExperimentId = dto.ExperimentDtoId;

                existingEntity.ParticipantTasks = dto.ParticipantTasksDto.Select(ptDto => new ParticipantTask
                {
                    Duration = ptDto.Duration,
                    DateTime = ptDto.DateTime,
                    TaskConfigurationId = ptDto.TaskConfigurationDtoId
                }).ToList();

                var success = await repository.UpdateAsync(existingEntity);
                return success
                    ? OperationResult.SuccessResult("Participant experiment updated successfully.")
                    : OperationResult.FailureResult("Failed to update the participant experiment.");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult("An error occurred while updating the participant experiment: " + ex.Message);
            }
        }

        public async Task<OperationResult> DeleteAsync(Guid id)
        {
            try
            {
                var existingEntity = await repository.GetSingleAsync(id);
                if (existingEntity == null)
                {
                    return OperationResult.FailureResult($"Participant experiment with ID {id} was not found.");
                }

                var success = await repository.DeleteAsync(existingEntity);
                return success
                    ? OperationResult.SuccessResult("Participant experiment deleted successfully.")
                    : OperationResult.FailureResult("Failed to delete the participant experiment.");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"An error occurred while deleting the participant experiment with ID {id}: {ex.Message}");
            }
        }

    }
}
