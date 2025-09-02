using CognitiveLoadMeasurer.Domain.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Factories.EyeTrackers;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Data;


namespace CognitiveLoadMeasurer.UseCases.Repository
{
    public class ParticipantTaskRecordedDataRepository: IParticipantTaskRecordedDataRepository
    {
        private readonly IRepository<ParticipantTaskRecordedData> repository;
        private readonly IParticipantTaskRecordedDataFactory participantTaskRecordedDataFactory;
        private readonly IParticipantTaskRecordedDataDtoFactory participantTaskRecordedDataDtoFactory;
        private readonly IParticipantTaskRepository participantTaskService;

        public ParticipantTaskRecordedDataRepository(
            IRepository<ParticipantTaskRecordedData> repository,
            IParticipantTaskRecordedDataFactory participantTaskRecordedDataFactory, 
            IParticipantTaskRecordedDataDtoFactory participantTaskRecordedDataDtoFactory,
            IParticipantTaskRepository participantTaskService
            )
        {
                this.repository = repository;
            this.participantTaskRecordedDataFactory=participantTaskRecordedDataFactory;
            this.participantTaskRecordedDataDtoFactory=participantTaskRecordedDataDtoFactory;
            this.participantTaskService=participantTaskService;

        }

        public async Task<OperationResult<List<ParticipantTaskRecordedData>>> GetAllAsync()
        {
            try
            {
                var data = await repository.GetAll()
                    .Include(x => x.ParticipantTask)
                    .ToListAsync();

                return OperationResult<List<ParticipantTaskRecordedData>>.SuccessResult(data);
            }
            catch (Exception ex)
            {
                return OperationResult<List<ParticipantTaskRecordedData>>.FailureResult($"Failed to retrieve data: {ex.Message}");
            }
        }

        public async Task<OperationResult<List<ParticipantTaskRecordedDataDto>>> GetAllParticipantTaskRecordedDataByPartTaskIdAsync(Guid partTaskId)
        {
            var result = await GetAllAsync();
            if (!result.Success)
                return OperationResult<List<ParticipantTaskRecordedDataDto>>.FailureResult(result.Message);

            // 🔍 Filter entities by ParticipantTaskId
            var filtered = result.Data
                .Where(ptr => ptr.ParticipantTaskId == partTaskId)
                .ToList();

            var dtos = filtered.Select(ptr =>
                participantTaskRecordedDataDtoFactory.Create(
                    ptr.Id,
                    ptr.GazeDataFilePath,
                    ptr.ScreenshotFilePath,
                    ptr.GazeToolkitOutputFilePath,
                    ptr.EmotivCortexOutputFolderPath,
                    ptr.EmotivStreamsSelected,
                    ptr.RecordedAt,
                    ptr.ParticipantTaskId
                )).ToList();

            return OperationResult<List<ParticipantTaskRecordedDataDto>>.SuccessResult(dtos);
        }


        public async Task<OperationResult<ParticipantTaskRecordedData>> GetByIdAsync(Guid participantTaskId, bool trackChanges = false)
        {
            try
            {
                IQueryable<ParticipantTaskRecordedData> query = repository.GetAll()
                    .Include(x => x.ParticipantTask)
                        .ThenInclude(et => et.TaskConfiguration);

                if (!trackChanges)
                    query = query.AsNoTracking();

                var result = await query.FirstOrDefaultAsync(x => x.ParticipantTaskId == participantTaskId);
                if (result == null)
                    return OperationResult<ParticipantTaskRecordedData>.FailureResult("ParticipantTaskRecordedData not found.");

                return OperationResult<ParticipantTaskRecordedData>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return OperationResult<ParticipantTaskRecordedData>.FailureResult($"Error: {ex.Message}");
            }
        }

        public async Task<OperationResult<ParticipantTaskRecordedDataDto>> GetParticipantTaskRecordedDataByIdAsync(Guid ptRecDataId, bool trackChanges = false)
        {
            try
            {
                IQueryable<ParticipantTaskRecordedData> query = repository.GetAll()
                    .Include(x => x.ParticipantTask)
                        .ThenInclude(et => et.TaskConfiguration);

                if (!trackChanges)
                    query = query.AsNoTracking();

                var ptr = await query.FirstOrDefaultAsync(x => x.Id == ptRecDataId);
                if (ptr == null)
                    return OperationResult<ParticipantTaskRecordedDataDto>.FailureResult("ParticipantTaskRecordedData not found.");
                var ptrDto = participantTaskRecordedDataDtoFactory.Create(
                                    ptr.Id,
                                    ptr.GazeDataFilePath,
                                    ptr.ScreenshotFilePath,
                                    ptr.GazeToolkitOutputFilePath,
                                    ptr.EmotivCortexOutputFolderPath,
                                    ptr.EmotivStreamsSelected,
                                    ptr.RecordedAt,
                                    ptr.ParticipantTaskId);
              
                return OperationResult<ParticipantTaskRecordedDataDto>.SuccessResult(ptrDto);
            }
            catch (Exception ex)
            {
                return OperationResult<ParticipantTaskRecordedDataDto>.FailureResult($"Error: {ex}");
            }
        }



        public async Task<OperationResult<List<ParticipantTaskRecordedData>>> GetByParticipantIdsAsync(List<Guid> participantIds, bool trackChanges = false)
        {
            try
            {
                IQueryable<ParticipantTaskRecordedData> query = repository.GetAll()
                    .Include(x => x.ParticipantTask)
                    .Where(x => participantIds.Contains(x.ParticipantTask.ParticipantId));

                if (!trackChanges)
                    query = query.AsNoTracking();

                var data = await query.ToListAsync();
                return OperationResult<List<ParticipantTaskRecordedData>>.SuccessResult(data);
            }
            catch (Exception ex)
            {
                return OperationResult<List<ParticipantTaskRecordedData>>.FailureResult($"Error retrieving data: {ex.Message}");
            }
        }



        public async Task<OperationResult<ParticipantTaskRecordedData>> SaveAsync(ParticipantTaskRecordedDataDto dto)
        {
            if (dto == null)
                return OperationResult<ParticipantTaskRecordedData>.FailureResult("DTO cannot be null.");

            try
            {
                var pTaskResult = await participantTaskService.GetByIdAsync(dto.ParticipantTaskId);
                if (!pTaskResult.Success)
                    return OperationResult<ParticipantTaskRecordedData>.FailureResult(pTaskResult.Message);

                var entity = participantTaskRecordedDataFactory.Create(
                    dto.ParticipantTaskRecordedDataDtoId != Guid.Empty ? dto.ParticipantTaskRecordedDataDtoId : Guid.NewGuid(),
                    dto.GazeDataFilePath,
                    dto.ScreenshotFilePath,
                    dto.GazeToolkitOutputFilePath,
                    dto.EmotivCortexOutputFolderPath,
                    dto.EmotivStreamsSelected,
                    dto.RecordedAt,
                    dto.ParticipantTaskId,
                    pTaskResult.Data
                );

                var saved = await repository.CreateAsync(entity);
                return OperationResult<ParticipantTaskRecordedData>.SuccessResult(saved);
            }
            catch (Exception ex)
            {
                return OperationResult<ParticipantTaskRecordedData>.FailureResult($"Save failed: {ex.Message}");
            }
        }


        public async Task<OperationResult<bool>> UpdateAsync(ParticipantTaskRecordedDataDto dto)
        {
            if (dto == null)
            {
                return OperationResult<bool>.FailureResult("DTO cannot be null.");
            }

            try
            {
                var existingRecord = await repository.GetSingleAsync(dto.ParticipantTaskRecordedDataDtoId);
                if (existingRecord == null)
                {
                    return OperationResult<bool>.FailureResult($"ParticipantTaskRecordedData with ID {dto.ParticipantTaskRecordedDataDtoId} was not found.");
                }
                existingRecord.ParticipantTaskId = dto.ParticipantTaskId;
                existingRecord.GazeDataFilePath = dto.GazeDataFilePath;
                existingRecord.ScreenshotFilePath = dto.ScreenshotFilePath;
                existingRecord.GazeToolkitOutputFilePath = dto.GazeToolkitOutputFilePath;
                existingRecord.EmotivCortexOutputFolderPath = dto.EmotivCortexOutputFolderPath;
                existingRecord.EmotivStreamsSelected = dto.EmotivStreamsSelected;
                var result = await repository.UpdateAsync(existingRecord);
                existingRecord.RecordedAt = dto.RecordedAt;

                return OperationResult<bool>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return OperationResult<bool>.FailureResult($"An error occurred while updating the data: {ex.Message}");
            }
        }

        public async Task<OperationResult<bool>> DeleteAsync(Guid id)
        {
            try
            {
                var existingEntity = await repository.GetSingleAsync(id);
                if (existingEntity == null)
                {
                    return OperationResult<bool>.FailureResult($"ParticipantTaskRecordedData with ID {id} was not found.");
                }

                var result = await repository.DeleteAsync(existingEntity);
                return OperationResult<bool>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return OperationResult<bool>.FailureResult($"An error occurred while deleting the data: {ex.Message}");
            }
        }




      
      



    }

}
