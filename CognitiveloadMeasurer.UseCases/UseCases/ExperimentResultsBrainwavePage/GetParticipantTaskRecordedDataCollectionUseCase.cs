using CognitiveloadMeasurer.UseCases.Helpers;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsBrainwavePage
{
    public class GetParticipantTaskRecordedDataCollectionUseCase: IGetParticipantTaskRecordedDataCollectionUseCase
    {
        private readonly IParticipantTaskRepository participantTaskRepository;
        private readonly IExperimentRepository experimentRepository;
        private readonly IParticipantTaskRecordedDataRepository participantTaskRecordedDataRepository;
        private readonly IAppLogger appLogger;

        public GetParticipantTaskRecordedDataCollectionUseCase(
       IParticipantTaskRepository participantTaskRepository,
       IExperimentRepository experimentRepository,
       IParticipantTaskRecordedDataRepository participantTaskRecordedDataRepository,
       IAppLogger appLogger

       )
        {
            this.participantTaskRepository=participantTaskRepository;
            this.experimentRepository=experimentRepository;
            this.participantTaskRecordedDataRepository=participantTaskRecordedDataRepository;
            this.appLogger=appLogger;
        }


        public async Task<OperationResult<List<ParticipantTaskRecordedDataDto>>> ExecuteAsync(Guid expId)
        {
            try
            {
                var expDto = await experimentRepository.GetExperimentWithExperimentTasksAsync(expId);
                var pTasks = await participantTaskRepository.GetByExperimentIdAsync(expId);
                if (!pTasks.Success)
                {
                    appLogger.LogError($"Failed to retrieve ParticipantTaskDto collection on GetParticipantTaskRecordedDataCollectionUseCase: {pTasks.Message}");
                    return OperationResult<List<ParticipantTaskRecordedDataDto>>.FailureResult(pTasks.Message);
                }

                var ptrdIds = pTasks.Data
                    .Select(pt => pt.ParticipantTaskRecordedDataDtoId)
                    .Where(id => id != Guid.Empty)
                    .Distinct()
                    .ToList();

                var ptrdResults = await Task.WhenAll(
                    ptrdIds.Select(id => participantTaskRecordedDataRepository.GetParticipantTaskRecordedDataByIdAsync(id))
                );

                var failed = ptrdResults.Where(r => !r.Success).ToList();
                if (failed.Any())
                {
                    var msg = string.Join("; ", failed.Select(f => f.Message));
                    appLogger.LogError($"Failed to retrieve some ParticipantTaskRecordedData entries: {msg}");
                    return OperationResult<List<ParticipantTaskRecordedDataDto>>.FailureResult(msg);
                }

                var ptrDtoList = ptrdResults.Select(r => r.Data).ToList();

                foreach (var ptrDto in ptrDtoList)
                {
                    var streamKeys = EmotivFilePathHelper.ParseStreams(ptrDto.EmotivStreamsSelected);
                    ptrDto.EmotivStreamFilePaths = streamKeys
                        .Select(streamKey => EmotivFilePathHelper.GetFilePath(ptrDto.EmotivCortexOutputFolderPath, ptrDto.ParticipantTaskId.ToString(), streamKey))
                        .Where(File.Exists) // Optional: filter to existing files only
                        .ToList();
                }

                return OperationResult<List<ParticipantTaskRecordedDataDto>>.SuccessResult(ptrDtoList);
            }
            catch (Exception ex)
            {
                return OperationResult<List<ParticipantTaskRecordedDataDto>>.FailureResult($"Error creating export: {ex.Message}");
            }
        }


    }
}
