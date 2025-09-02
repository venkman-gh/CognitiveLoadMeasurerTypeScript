using CognitiveloadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPage.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPage
{
    public class SaveOrUpdateTaskConfigurationUseCase : ISaveOrUpdateTaskConfigurationUseCase
    {
        private readonly ITaskConfigurationRepository taskConfigurationRepository;
        private readonly ITaskConfigurationDtoFactory taskConfigurationDtoFactory;
        private readonly IExperimentTaskRepository experimentTaskRepository;
        private readonly IExperimentTaskDtoFactory experimentTaskDtoFactory;
        private readonly IExperimentRepository experimentRepository;
        private readonly IShapeImageRepository shapeImageRepository;
        private readonly IShapeImageDtoFactory shapeImageDtoFactory;
        private readonly ITaskConfigurationShapeImageRepository taskConfigurationShapeImageRepository;
        private readonly ITaskConfigurationShapeImageDtoFactory taskConfigurationshapeImageDtoFactory;
        private readonly IAppLogger appLogger;
        private readonly IMunznerRankingSerializer munznerRankingSerializer;

        public SaveOrUpdateTaskConfigurationUseCase(
            ITaskConfigurationRepository taskConfigurationRepository,
            ITaskConfigurationDtoFactory taskConfigurationDtoFactory,
            IExperimentTaskRepository experimentTaskRepository,
            IExperimentTaskDtoFactory experimentTaskDtoFactory,
            IExperimentRepository experimentRepository,
            IShapeImageRepository shapeImageRepository,
            IShapeImageDtoFactory shapeImageDtoFactory,
            ITaskConfigurationShapeImageRepository taskConfigurationShapeImageRepository,
            ITaskConfigurationShapeImageDtoFactory taskConfigurationshapeImageDtoFactory,
            IAppLogger appLogger,
            IMunznerRankingSerializer munznerRankingSerializer
            )
        {
            this.taskConfigurationRepository=taskConfigurationRepository;
            this.taskConfigurationDtoFactory=taskConfigurationDtoFactory;
            this.experimentTaskRepository=experimentTaskRepository;
            this.experimentTaskDtoFactory=experimentTaskDtoFactory;
            this.experimentRepository=experimentRepository;
            this.shapeImageRepository=shapeImageRepository;
            this.shapeImageDtoFactory=shapeImageDtoFactory;
            this.taskConfigurationShapeImageRepository=taskConfigurationShapeImageRepository;
            this.taskConfigurationshapeImageDtoFactory=taskConfigurationshapeImageDtoFactory;
            this.appLogger=appLogger;
            this.munznerRankingSerializer=munznerRankingSerializer;
        }


        public async Task<OperationResult> ExecuteAsync(ExperimentDto expDto, Guid taskConfigId, string title, string description, string hexBackgroundColor, int rows, int columns, ICollection<TaskConfigurationShapeImageDto> taskConfigurationShapeImageDtos, Guid solutionShapeImageId, bool enableAnimation, List<MunznerRanking> selectedMunznerRankings)
        {
            var existingEntity = await taskConfigurationRepository.GetByIdAsync(taskConfigId);
            if (!existingEntity.Success)
            {
                return await SaveAsync(expDto, taskConfigId, title, description, hexBackgroundColor, rows, columns, taskConfigurationShapeImageDtos, solutionShapeImageId, enableAnimation, selectedMunznerRankings);  
            }
            else
            {
               return await UpdateAsync(existingEntity.Data, expDto.GridComplexityBaselineSize, title, description, hexBackgroundColor, rows, columns, taskConfigurationShapeImageDtos, solutionShapeImageId, enableAnimation, selectedMunznerRankings);
            }

        }


        private async Task<OperationResult> SaveAsync(ExperimentDto expDto, Guid taskConfigId, string title, string description, string hexBackgroundColor, int rows, int columns, ICollection<TaskConfigurationShapeImageDto> taskConfigurationShapeImageDtos, Guid solutionShapeImageId, bool enableAnimation, List<MunznerRanking> selectedMunznerRankings)
        {
            var errorMessages = new List<string>();

            Random rnd = new Random();
            int solutionRow = rnd.Next(rows);
            int solutionColumn = rnd.Next(columns);

            // 1. Create TaskConfiguration
            var solutionShapeImageDto = await shapeImageRepository.GetShapeImageDtoAsync(solutionShapeImageId);
            if (!solutionShapeImageDto.Success)
            {
                appLogger.LogFatal($"Failed to retrieve solutionShapeImageDto in use case SaveOrUpdateTaskConfigurationUseCase: {solutionShapeImageDto.Message}");
                return OperationResult.FailureResult(solutionShapeImageDto.Message);
            }
            var shapeImageDtos = await PreloadShapeImageDtosAsync(taskConfigurationShapeImageDtos);
            if (!shapeImageDtos.Success)
            {
                appLogger.LogFatal($"Failed to generate dictionary of ShapeImageDtos in use case SaveOrUpdateTaskConfigurationUseCase: {shapeImageDtos.Message}");
                return OperationResult.FailureResult(shapeImageDtos.Message);
            }
            TaskConfigurationDto taskConfigDto = taskConfigurationDtoFactory.Create(
                taskConfigId, title, description, hexBackgroundColor, rows, columns, taskConfigurationShapeImageDtos,
                solutionColumn, solutionRow, expDto.GridComplexityBaselineSize,
                solutionShapeImageId, solutionShapeImageDto.Data,
                enableAnimation, shapeImageDtos.Data, munznerRankingSerializer.Serialize(selectedMunznerRankings));
         
       
        var existingEntity = await taskConfigurationRepository.GetByIdAsync(taskConfigId);
            if (existingEntity.Success) 
            {   //Meaning there is already a taskconfiguration with this existing id which should not be the case when creating a new one.
                    appLogger.LogFatal($"There already exists a TaskConfiguration with id {taskConfigId}. Failure occurs in use case SaveOrUpdateTaskConfigurationUseCase: {existingEntity.Message}");
                    return OperationResult.FailureResult($"{existingEntity.Message}");
            }

            var taskConfig = await taskConfigurationRepository.SaveAsync(taskConfigDto);
            if (!taskConfig.Success)
            {
                appLogger.LogFatal($"Failed to save TaskConfiguration with id {taskConfigDto.TaskConfigurationDtoId}. Failure occurs in use case SaveOrUpdateTaskConfigurationUseCase: {existingEntity.Message}");
                return OperationResult.FailureResult("Save error: " + taskConfig.Message);
            }

            // Create TaskConfigurationShapeImages
            // Because taskConfigurationRepository.SaveAsync will also save the related taskConfigurationShapeImage objects but without the correct animation settings, we first delete any existing ones before adding them again.
            var allTaskShapeImages = await taskConfigurationShapeImageRepository.GetAllAsync();
            if (!allTaskShapeImages.Success)
            {
                appLogger.LogError($"Failed to retrieve list of allTaskShapeImages or {taskConfigDto.TaskConfigurationDtoId} has no taskShapeImages. Failure occurs in use case SaveOrUpdateTaskConfigurationUseCase: {allTaskShapeImages.Message}");
              //  return OperationResult.FailureResult(allTaskShapeImages.Message);
            }
            var existingTaskShapeImages = allTaskShapeImages.Data.Where(s => s.TaskConfigurationId == taskConfigId).ToList();
            foreach (var existingTaskShapeImage in existingTaskShapeImages)
            {
                var updateResult = await taskConfigurationShapeImageRepository.DeleteAsync(existingTaskShapeImage.Id);
                if (!updateResult.Success)
                {
                    appLogger.LogFatal($"Failed to delete TaskConfiguration with id {existingTaskShapeImage.Id}. Failure occurs in use case SaveOrUpdateTaskConfigurationUseCase: {updateResult.Message}");
                    errorMessages.Add(updateResult.Message);
                }
            }
            // Now recreate the collection of dtos since the original dto collection references 
            var newDtos = taskConfigurationShapeImageDtos.Select(x =>
            {
                return taskConfigurationshapeImageDtoFactory.Create(
                    taskConfigId,
                    x.ShapeImageDto,
                    x.RotationSpeed,
                    x.RotateClockwise,
                    x.UseOrbit,
                    taskConfigDto // ✅ This TaskConfigurationDto was saved, now clean
                );
            }).ToList();

            if (taskConfigurationShapeImageDtos != null)
            {
                foreach (var taskShapeImageDto in newDtos)
                {
                    var tcShapeImage = await taskConfigurationShapeImageRepository.SaveAsync(taskShapeImageDto);
                    if (!tcShapeImage.Success)
                    {
                        appLogger.LogFatal($"Error while saving TaskConfigurationShapeImageDto in use case SaveOrUpdateTaskConfigurationUseCase: {tcShapeImage.Message}");
                    }
                }
            }

            var tc = await taskConfigurationRepository.GetByIdAsync(taskConfigDto.TaskConfigurationDtoId); //This retrieves the related shapeImage data


            // Create and save the ExperimentTask linking this TaskConfiguration to an Experiment.
            ExperimentTaskDto newExpTask = experimentTaskDtoFactory.CreateWithTaskConfiguration(Guid.NewGuid(), expDto.ExperimentId, taskConfigDto.TaskConfigurationDtoId, tc.Data);
            var expTask = await experimentTaskRepository.SaveAsync(newExpTask);
            if (!expTask.Success)
            {
                appLogger.LogFatal($"Failed to save ExperimentTask with id {newExpTask.ExperimentTaskId}. Failure occurs in use case SaveOrUpdateTaskConfigurationUseCase: {existingEntity.Message}");
                return OperationResult.FailureResult(expTask.Message);
            }
            return OperationResult.SuccessResult();
        }

        private async Task<OperationResult> UpdateAsync(TaskConfiguration taskConfiguration, int maxGridSize, string nr, string description, string hexBackgroundColor, int rows, int columns, ICollection<TaskConfigurationShapeImageDto> taskConfigurationShapeImageDtos, Guid solutionShapeImageId, bool enableAnimation, List<MunznerRanking> selectedMunznerRankings)
        {
            var errorMessages = new List<string>();

            // bewaar: TaskConfiguration, ExperimentTask, lijst van TaskConfigurationShapeImage
            // 1. Create TaskConfiguration
            var solutionShapeImageDto = await shapeImageRepository.GetShapeImageDtoAsync(solutionShapeImageId);
            if (!solutionShapeImageDto.Success)
            {
                appLogger.LogFatal($"Failed to retrieve solutionShapeImageDto with id {solutionShapeImageId}. Failure occurs in use case SaveOrUpdateTaskConfigurationUseCase: {solutionShapeImageDto.Message}");
                return OperationResult.FailureResult(solutionShapeImageDto.Message);
            }
            var shapeImageDtos = await PreloadShapeImageDtosAsync(taskConfigurationShapeImageDtos);

            TaskConfigurationDto taskConfigDto = taskConfigurationDtoFactory.Create(
                taskConfiguration.Id, nr, description, hexBackgroundColor, rows, columns, taskConfigurationShapeImageDtos, taskConfiguration.SolutionColumn, taskConfiguration.SolutionRow,
              maxGridSize, 
                solutionShapeImageId, solutionShapeImageDto.Data, enableAnimation, shapeImageDtos.Data, munznerRankingSerializer.Serialize(selectedMunznerRankings));

            var existingEntity = await taskConfigurationRepository.GetByIdAsync(taskConfiguration.Id);
            if (!existingEntity.Success)
            {
                appLogger.LogFatal($"Failed to retrieve solutionShapeImageDto with id {solutionShapeImageId}. Failure occurs in use case SaveOrUpdateTaskConfigurationUseCase: {solutionShapeImageDto.Message}");
                return OperationResult.FailureResult($"{existingEntity.Message}");
            }
            // Update TaskConfiguration
            var taskConfigResult = await taskConfigurationRepository.UpdateAsync(taskConfigDto);
            if (!taskConfigResult.Success)
            {
                appLogger.LogFatal($"Failed to update taskConfiguration with id {taskConfigDto.TaskConfigurationDtoId}. Failure occurs in use case SaveOrUpdateTaskConfigurationUseCase: {taskConfigResult.Message}");
                return OperationResult.FailureResult(taskConfigResult.Message);
            }
            // 2. Update TaskConfigurationShapeImages
            // Update ExperimentTask not necessary
            // Remove existing TaskConfigurationShapeImages and add new ones. 
            var allTaskShapeImages = await taskConfigurationShapeImageRepository.GetAllAsync();
            if (!allTaskShapeImages.Success)
            {
                appLogger.LogFatal($"Failed to retrieve list of allTaskShapeImages. Failure occurs in use case SaveOrUpdateTaskConfigurationUseCase: {allTaskShapeImages.Message}");
                return OperationResult.FailureResult(allTaskShapeImages.Message);
            }
            var existingTaskShapeImages = allTaskShapeImages.Data.Where(s => s.TaskConfigurationId == existingEntity.Data.Id).ToList();
            foreach (var existingTaskShapeImage in existingTaskShapeImages)
            {
                var updateResult = await taskConfigurationShapeImageRepository.DeleteAsync(existingTaskShapeImage.Id);
                if (!updateResult.Success)
                {
                    appLogger.LogFatal($"Failed to delete TaskConfiguration with id {existingTaskShapeImage.Id}. Failure occurs in use case SaveOrUpdateTaskConfigurationUseCase: {updateResult.Message}");
                    errorMessages.Add(updateResult.Message);
                }
            }

            if (taskConfigurationShapeImageDtos != null)
            {
                foreach (var taskShapeImageDto in taskConfigurationShapeImageDtos)
                {
                    var tcShapeImage = await taskConfigurationShapeImageRepository.SaveAsync(taskShapeImageDto);
                    if (!tcShapeImage.Success)
                    {
                        errorMessages.Add(tcShapeImage.Message);
                    }
                }
            }
            return errorMessages.Any()
                ? OperationResult.FailureResult(string.Join(Environment.NewLine, errorMessages))
                : OperationResult.SuccessResult();
        }


        public async Task<OperationResult> SaveTaskConfigurationAsync(ExperimentDto expDto, TaskConfigurationDto tDto)
        {
            var deserializedMunznerEnums = munznerRankingSerializer.Deserialize(tDto.MunznerRankingCsv);
            return await SaveAsync(expDto, tDto.TaskConfigurationDtoId, tDto.Nr, tDto.Description, tDto.HexBackgroundColor, tDto.Rows, tDto.Columns, tDto.TaskConfigurationShapeImageDtos, tDto.SolutionShapeImageDtoId, tDto.EnableAnimation, deserializedMunznerEnums);
        }

        public async Task<OperationResult> UpdateTaskConfigurationAsync(TaskConfigurationDto taskConfigurationDto)
        {
            return await taskConfigurationRepository.UpdateAsync(taskConfigurationDto);
        }

        //private Task<OperationResult<Dictionary<Guid, ShapeImageDto>>> PreloadShapeImageDtosAsync(IEnumerable<TaskConfigurationShapeImageDto> taskConfigurationShapeImageDtos)
        //{
        //    var result = taskConfigurationShapeImageDtos
        //        .Where(tcs => tcs.ShapeImageDto != null)
        //        .GroupBy(tcs => tcs.ShapeImageDto!.ShapeImageDtoId) // avoid duplicates
        //        .Select(g => g.First())
        //        .ToDictionary(
        //            tcs => tcs.ShapeImageDto!.ShapeImageDtoId,
        //            tcs => tcs.ShapeImageDto!
        //        );

        //    return Task.FromResult(OperationResult<Dictionary<Guid, ShapeImageDto>>.SuccessResult(result));
        //}

        private async Task<OperationResult<Dictionary<Guid, ShapeImageDto>>> PreloadShapeImageDtosAsync(IEnumerable<TaskConfigurationShapeImageDto> taskConfigurationShapeImageDtos)
        {
            var shapeImageIds = taskConfigurationShapeImageDtos
                .Where(tcs => tcs.ShapeImageDto != null)
                .Select(tcs => tcs.ShapeImageDto.ShapeImageDtoId)
                .Distinct()
                .ToList();

            if (!shapeImageIds.Any())
                return OperationResult<Dictionary<Guid, ShapeImageDto>>.SuccessResult(new Dictionary<Guid, ShapeImageDto>());

            var shapeImageResults = await Task.WhenAll(shapeImageIds.Select(id => shapeImageRepository.GetByIdAsync(id)));

            var failures = shapeImageResults.Where(r => !r.Success).ToList();
            if (failures.Any())
            {
                var errorMessages = string.Join("; ", failures.Select(f => f.Message));
                return OperationResult<Dictionary<Guid, ShapeImageDto>>.FailureResult($"Failed to preload shape images: {errorMessages}");
            }

            var result = shapeImageResults
                .Where(r => r.Success && r.Data != null)
                .ToDictionary(
                    r => r.Data.Id,
                    r => shapeImageDtoFactory.Create(
                        r.Data.Id,
                        r.Data.FileName,
                        r.Data.Data,
                        r.Data.FileExtension
                    ));

            return OperationResult<Dictionary<Guid, ShapeImageDto>>.SuccessResult(result);
        }



    }
}