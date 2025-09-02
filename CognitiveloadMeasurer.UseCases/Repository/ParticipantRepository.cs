using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.Domain.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace CognitiveLoadMeasurer.UseCases.Repository
{
    public class ParticipantRepository : IParticipantRepository
    {
        private readonly IRepository<Participant> repository;
        private readonly IParticipantFactory participantFactory;
        private readonly IParticipantDtoFactory participantDtoFactory;

        public ParticipantRepository(IRepository<Participant> repository, IParticipantFactory participantFactory, IParticipantDtoFactory participantDtoFactory)
        {
            this.repository = repository;
            this.participantFactory = participantFactory;
            this.participantDtoFactory = participantDtoFactory;
        }

        public async Task<OperationResult<List<Participant>>> GetAllAsync()
        {
            try
            {
                var result = await repository.GetAll().ToListAsync();
                return OperationResult<List<Participant>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return OperationResult<List<Participant>>.FailureResult("Error retrieving participants: " + ex.Message);
            }
        }

        public async Task<OperationResult<List<ParticipantDto>>> GetAllParticipantsAsync()
        {
            var result = await GetAllAsync();
            if (!result.Success)
                return OperationResult<List<ParticipantDto>>.FailureResult(result.Message);

            var dtos = result.Data.Select(p => participantDtoFactory.Create(p.Id, p.Name)).ToList();
            return OperationResult<List<ParticipantDto>>.SuccessResult(dtos);
        }

        public async Task<OperationResult<List<ParticipantDto>>> GetAllParticipantsByExperimentAsync(ExperimentDto expDto)
        {
            if (expDto.ParticipantsInExperimentDto == null || !expDto.ParticipantsInExperimentDto.Any())
            {
                return OperationResult<List<ParticipantDto>>.FailureResult("No participant references found in experiment.");
            }

            var participantIds = expDto.ParticipantsInExperimentDto
                .Select(p => p.ParticipantDtoId)
                .Distinct()
                .ToList();

            var participants = await repository.GetAll()
                .Where(p => participantIds.Contains(p.Id))
                .AsNoTracking()
                .ToListAsync();

            var dtos = participants
                .Select(p => participantDtoFactory.Create(p.Id, p.Name))
                .ToList();

            return OperationResult<List<ParticipantDto>>.SuccessResult(dtos);
        }



        public async Task<OperationResult<Participant>> GetByIdAsync(Guid id)
        {
            try
            {
                var entity = await repository.GetAll().FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null)
                    return OperationResult<Participant>.FailureResult($"Participant with ID {id} not found.");
                return OperationResult<Participant>.SuccessResult(entity);
            }
            catch (Exception ex)
            {
                return OperationResult<Participant>.FailureResult("Error retrieving participant: " + ex.Message);
            }
        }

        public async Task<OperationResult<ParticipantDto>> GetParticipantByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
                return OperationResult<ParticipantDto>.FailureResult("Id of participant cannot be empty.");

            var result = await GetByIdAsync(id);
            if (!result.Success)
                return OperationResult<ParticipantDto>.FailureResult(result.Message);

            return OperationResult<ParticipantDto>.SuccessResult(participantDtoFactory.Create(result.Data.Id, result.Data.Name));
        }

        public async Task<OperationResult<List<ParticipantDto>>> GetByIdsAsync(List<Guid> ids)
        {
            try
            {
                if (ids == null || !ids.Any())
                {
                    return OperationResult<List<ParticipantDto>>.SuccessResult(new List<ParticipantDto>());
                }

                var participants = await repository.GetAll()
                    .Where(p => ids.Contains(p.Id))
                    .AsNoTracking()
                    .ToListAsync();

                var dtos = participants
                    .Select(p => participantDtoFactory.Create(p.Id, p.Name))
                    .ToList();

                return OperationResult<List<ParticipantDto>>.SuccessResult(dtos);
            }
            catch (Exception ex)
            {
                return OperationResult<List<ParticipantDto>>.FailureResult($"Failed to retrieve participants: {ex.Message}");
            }
        }


        public async Task<OperationResult<Participant>> SaveAsync(ParticipantDto dto)
        {
            if (dto == null)
                return OperationResult<Participant>.FailureResult("DTO cannot be null.");

            var participant = participantFactory.Create(
                dto.ParticipantDtoId != Guid.Empty ? dto.ParticipantDtoId : Guid.NewGuid(),
                dto.Name);

            try
            {
                var saved = await repository.CreateAsync(participant);
                return OperationResult<Participant>.SuccessResult(saved);
            }
            catch (Exception ex)
            {
                return OperationResult<Participant>.FailureResult("Error saving participant: " + ex.Message);
            }
        }

        public async Task<OperationResult> UpdateAsync(ParticipantDto dto)
        {
            if (dto == null)
                return OperationResult.FailureResult("DTO cannot be null.");

            var existing = await repository.GetSingleAsync(dto.ParticipantDtoId);
            if (existing == null)
                return OperationResult.FailureResult($"Participant with ID {dto.ParticipantDtoId} was not found.");

            existing.Name = dto.Name;

            try
            {
                var updated = await repository.UpdateAsync(existing);
                return updated ? OperationResult.SuccessResult() : OperationResult.FailureResult("Update failed.");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult("Error updating participant: " + ex.Message);
            }
        }

        public async Task<OperationResult> DeleteAsync(Guid id)
        {
            try
            {
                var existing = await repository.GetSingleAsync(id);
                if (existing == null)
                    return OperationResult.FailureResult($"Participant with ID {id} not found.");

                var result = await repository.DeleteAsync(existing);
                return result ? OperationResult.SuccessResult() : OperationResult.FailureResult("Delete failed.");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult("Error deleting participant: " + ex.Message);
            }
        }
    }

}
