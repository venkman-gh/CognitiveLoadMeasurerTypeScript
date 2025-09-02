using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.Domain.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace CognitiveLoadMeasurer.UseCases.Repository
{
    public class ResearcherRepository : IResearcherRepository
    {
        private readonly IRepository<Researcher> repository;
        private readonly IResearcherFactory researcherFactory;
        private readonly IParticipantRepository participantService;

        public ResearcherRepository(IRepository<Researcher> repository, IResearcherFactory researcherFactory, IParticipantRepository participantService)
        {
            this.repository = repository;
            this.researcherFactory = researcherFactory;
            this.participantService = participantService;
        }

        public async Task<OperationResult<List<Researcher>>> GetAllAsync()
        {
            try
            {
                var result = await repository.GetAll()
                    .AsNoTracking()
                    .Include(p => p.CreatedExperiments)
                    .ToListAsync();

                return OperationResult<List<Researcher>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return OperationResult<List<Researcher>>.FailureResult("Error fetching researchers: " + ex.Message);
            }
        }

        public async Task<OperationResult<Researcher>> GetByIdAsync(Guid id)
        {
            try
            {
                var researcher = await repository.GetAll()
                    .AsNoTracking()
                    .Include(p => p.CreatedExperiments)
                    .FirstOrDefaultAsync(x => x.Id == id);

                return researcher == null
                    ? OperationResult<Researcher>.FailureResult("Researcher not found.")
                    : OperationResult<Researcher>.SuccessResult(researcher);
            }
            catch (Exception ex)
            {
                return OperationResult<Researcher>.FailureResult("Error retrieving researcher: " + ex.Message);
            }
        }

        public async Task<OperationResult<Researcher>> SaveAsync(ResearcherDto dto)
        {
            if (dto == null)
                return OperationResult<Researcher>.FailureResult("DTO cannot be null.");

            try
            {
                var researcher = researcherFactory.Create(
                    dto.ResearcherDtoId != Guid.Empty ? dto.ResearcherDtoId : Guid.NewGuid(),
                    dto.FirstName,
                    dto.LastName);

                var result = await repository.CreateAsync(researcher);
                return result == null
                    ? OperationResult<Researcher>.FailureResult("Failed to create researcher.")
                    : OperationResult<Researcher>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return OperationResult<Researcher>.FailureResult("Error saving researcher: " + ex.Message);
            }
        }

        public async Task<OperationResult> UpdateAsync(ResearcherDto dto)
        {
            if (dto == null)
                return OperationResult.FailureResult("DTO cannot be null.");

            try
            {
                var existingResearcher = await repository.GetSingleAsync(dto.ResearcherDtoId);
                if (existingResearcher == null)
                    return OperationResult.FailureResult($"Researcher with ID {dto.ResearcherDtoId} not found.");

                existingResearcher.FirstName = dto.FirstName;
                existingResearcher.LastName = dto.LastName;

                existingResearcher.CreatedExperiments = dto.CreatedExperiments?
                    .Select(eDto => new Experiment { Id = eDto.ExperimentId }).ToList();

                var updated = await repository.UpdateAsync(existingResearcher);
                return updated
                    ? OperationResult.SuccessResult()
                    : OperationResult.FailureResult("Failed to update researcher.");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult("Error updating researcher: " + ex.Message);
            }
        }

        public async Task<OperationResult> DeleteAsync(Guid id)
        {
            try
            {
                var existingResearcher = await repository.GetSingleAsync(id);
                if (existingResearcher == null)
                    return OperationResult.FailureResult($"Researcher with ID {id} not found.");

                var participantIdsToDelete = existingResearcher.CreatedExperiments?
                    .SelectMany(exp => exp.ParticipantsInExperiment.Select(pe => pe.ParticipantId))
                    .Distinct()
                    .ToList() ?? new List<Guid>();

                foreach (var participantId in participantIdsToDelete)
                {
                    var result = await participantService.DeleteAsync(participantId);
                    if (!result.Success)
                        return result;
                }

                var deleted = await repository.DeleteAsync(existingResearcher);
                return deleted
                    ? OperationResult.SuccessResult()
                    : OperationResult.FailureResult("Failed to delete researcher.");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult("Error deleting researcher: " + ex.Message);
            }
        }
    }


}
