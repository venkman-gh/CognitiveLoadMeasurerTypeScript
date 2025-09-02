using CognitiveLoadMeasurer.Domain.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace CognitiveLoadMeasurer.UseCases.Repository
{
    public class TaskConfigurationRepository : ITaskConfigurationRepository
    {
        private readonly IRepository<TaskConfiguration> repository;
        private readonly ITaskConfigurationFactory taskConfigurationFactory;
        private readonly ITaskConfigurationDtoFactory taskConfigurationDtoFactory;
        private readonly IShapeImageDtoFactory shapeImageDtoFactory;
        private readonly ITaskConfigurationShapeImageDtoFactory taskConfigurationShapeImageDtoFactory;
        private readonly IAppLogger appLogger;

        public TaskConfigurationRepository(
            IRepository<TaskConfiguration> repository,
            ITaskConfigurationFactory taskConfigurationFactory,
            ITaskConfigurationDtoFactory taskConfigurationDtoFactory,
            IShapeImageDtoFactory shapeImageDtoFactory,
            ITaskConfigurationShapeImageDtoFactory taskConfigurationShapeImageDtoFactory,
            IAppLogger appLogger
            )
        {
            this.repository = repository;
            this.taskConfigurationFactory=taskConfigurationFactory;
            this.taskConfigurationDtoFactory=taskConfigurationDtoFactory;
            this.shapeImageDtoFactory=shapeImageDtoFactory;
            this.taskConfigurationShapeImageDtoFactory=taskConfigurationShapeImageDtoFactory;
            this.appLogger=appLogger;
        }

        public async Task<OperationResult<List<TaskConfiguration>>> GetAllAsync()
        {
            try
            {
                var list = await repository.GetAll()
                    .Include(tc => tc.TaskConfigurationShapeImages).ThenInclude(tcs => tcs.ShapeImage)
                    .Include(x => x.SolutionShapeImage)
                    .AsNoTracking()
                    .ToListAsync();
                appLogger.LogInfo($"Successfully retrieved {list.Count()} taskconfigurations");
                return OperationResult<List<TaskConfiguration>>.SuccessResult(list);
            }
            catch (Exception ex)
            {
                appLogger.LogFatal($"An error occurred while retrieving task configurations: " + ex.Message);
                return OperationResult<List<TaskConfiguration>>.FailureResult("An error occurred while retrieving task configurations: " + ex.Message);
            }
        }

        public async Task<OperationResult<List<TaskConfigurationDto>>> GetAllTaskConfigurationsAsync()
        {
            var configurationsResult = await GetAllAsync();
            if (!configurationsResult.Success)
            {
                appLogger.LogError($"Failed to retrieve all taskConfigurationsDto objects: {configurationsResult.Message}");
                return OperationResult<List<TaskConfigurationDto>>.FailureResult(configurationsResult.Message);
            }
            var configurations = configurationsResult.Data;

            var shapeImageDtos = configurations
                .SelectMany(tc => tc.TaskConfigurationShapeImages ?? new List<TaskConfigurationShapeImage>())
                .Where(tcs => tcs.ShapeImage != null)
                .Select(tcs => new
                {
                    tcs.ShapeImage.Id,
                    Dto = shapeImageDtoFactory.Create(
                        tcs.ShapeImage.Id,
                        tcs.ShapeImage.FileName,
                        tcs.ShapeImage.Data,
                        tcs.ShapeImage.FileExtension
                    )
                })
                .GroupBy(x => x.Id).Select(g => g.First())
                .ToDictionary(x => x.Id, x => x.Dto);

            var dtos = configurations.Select(tc =>
                taskConfigurationDtoFactory.Create(
                    tc.Id, tc.Nr, tc.Description, tc.HexBackgroundColor, tc.Rows, tc.Columns,
                    tc.TaskConfigurationShapeImages.Select(tcs => taskConfigurationShapeImageDtoFactory.Create(
                        tcs.TaskConfigurationId,
                        shapeImageDtos[tcs.ShapeImage.Id],
                        tcs.RotationSpeed, tcs.RotateClockwise, tcs.UseOrbit, null
                    )).ToList(),
                    tc.SolutionColumn, tc.SolutionRow,
                    tc.GridComplexityBaselineSize,
                    tc.SolutionShapeImageId,
                    shapeImageDtos[tc.SolutionShapeImage.Id],
                    tc.EnableAnimation,
                    shapeImageDtos, tc.MunznerRankingCsv
                )
            ).ToList();
            appLogger.LogInfo($"Successfully retrieved {dtos.Count()} TaskConfigurationDto objects");
            return OperationResult<List<TaskConfigurationDto>>.SuccessResult(dtos);
        }

        public async Task<OperationResult<TaskConfiguration>> GetByIdAsync(Guid id)
        {
            try
            {
                var result = await repository.GetAll()
                    .Include(tc => tc.TaskConfigurationShapeImages).ThenInclude(tcs => tcs.ShapeImage)
                    .Include(tc => tc.SolutionShapeImage)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(tc => tc.Id == id);

                if (result == null)
                {
                    appLogger.LogError($"TaskConfiguration with ID {id} not found.");
                    return OperationResult<TaskConfiguration>.FailureResult($"TaskConfiguration with ID {id} not found.");
                }
                appLogger.LogInfo($"Successfully retrieved TaskConfiguration {result.Id}");
                return OperationResult<TaskConfiguration>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                appLogger.LogFatal($"Error retrieving task configuration: " + ex.Message);
                return OperationResult<TaskConfiguration>.FailureResult("Error retrieving task configuration: " + ex.Message);
            }
        }

        public async Task<OperationResult<TaskConfigurationDto>> GetTaskConfigurationAsync(Guid id)
        {
            var result = await GetByIdAsync(id);
            if (!result.Success)
            {
                appLogger.LogError($"Error retrieving TaskConfigurationDto: " + result.Message);
                return OperationResult<TaskConfigurationDto>.FailureResult(result.Message);
            }
            var tc = result.Data;

            var shapeImageDtos = tc.TaskConfigurationShapeImages
                .Where(tcs => tcs.ShapeImage != null)
                .GroupBy(tcs => tcs.ShapeImage.Id)
                .ToDictionary(
                    g => g.Key,
                    g => shapeImageDtoFactory.Create(
                        g.Key,
                        g.First().ShapeImage.FileName,
                        g.First().ShapeImage.Data,
                        g.First().ShapeImage.FileExtension
                    )
                );


            var dto = taskConfigurationDtoFactory.Create(
                tc.Id, tc.Nr, tc.Description, tc.HexBackgroundColor, tc.Rows, tc.Columns,
                tc.TaskConfigurationShapeImages.Select(tcs =>
                    taskConfigurationShapeImageDtoFactory.Create(
                        tcs.TaskConfigurationId,
                        shapeImageDtos[tcs.ShapeImage.Id],
                        tcs.RotationSpeed, tcs.RotateClockwise, tcs.UseOrbit, null)).ToList(),
                tc.SolutionColumn, tc.SolutionRow,
                tc.GridComplexityBaselineSize,
                tc.SolutionShapeImageId,
                shapeImageDtos[tc.SolutionShapeImage.Id],
                tc.EnableAnimation,
                shapeImageDtos, tc.MunznerRankingCsv
            );
            appLogger.LogInfo($"Successfully retrieved TaskConfigurationDto {dto.TaskConfigurationDtoId}");
            return OperationResult<TaskConfigurationDto>.SuccessResult(dto);
        }

        public async Task<OperationResult<List<TaskConfigurationDto>>> GetByIdsAsync(List<Guid> ids)
        {
            try
            {
                if (ids == null || !ids.Any())
                {
                    return OperationResult<List<TaskConfigurationDto>>.SuccessResult(new List<TaskConfigurationDto>());
                }
                var configurations = await repository.GetAll()
                    .Where(tc => ids.Contains(tc.Id))
                    .Include(tc => tc.TaskConfigurationShapeImages)
                        .ThenInclude(tcs => tcs.ShapeImage)
                    .Include(tc => tc.SolutionShapeImage)
                    .AsNoTracking()
                    .ToListAsync();

                var shapeImageDtos = configurations
                    .SelectMany(tc => tc.TaskConfigurationShapeImages)
                    .Where(tcs => tcs.ShapeImage != null)
                    .Select(tcs => new
                    {
                        tcs.ShapeImage.Id,
                        Dto = shapeImageDtoFactory.Create(
                            tcs.ShapeImage.Id,
                            tcs.ShapeImage.FileName,
                            tcs.ShapeImage.Data,
                            tcs.ShapeImage.FileExtension
                            )
                    })
                    .GroupBy(x => x.Id)
                    .Select(g => g.First()) // avoid duplicate keys
                    .ToDictionary(x => x.Id, x => x.Dto);

                var dtos = configurations.Select(tc =>
                    taskConfigurationDtoFactory.Create(
                        tc.Id,
                        tc.Nr,
                        tc.Description,
                        tc.HexBackgroundColor,
                        tc.Rows,
                        tc.Columns,
                        tc.TaskConfigurationShapeImages
                            .Select(tcs => taskConfigurationShapeImageDtoFactory.Create(
                                tcs.TaskConfigurationId,
                                shapeImageDtos[tcs.ShapeImage.Id],
                                tcs.RotationSpeed,
                                tcs.RotateClockwise,
                                tcs.UseOrbit,
                                null
                            ))
                            .ToList(),
                        tc.SolutionColumn,
                        tc.SolutionRow,
                        tc.GridComplexityBaselineSize,
                        tc.SolutionShapeImageId,
                        shapeImageDtoFactory.Create(
                            tc.SolutionShapeImage.Id,
                            tc.SolutionShapeImage.FileName,
                            tc.SolutionShapeImage.Data,
                            tc.SolutionShapeImage.FileExtension                        ),
                        tc.EnableAnimation,
                        shapeImageDtos,
                        tc.MunznerRankingCsv
                    )
                ).ToList();
                appLogger.LogInfo($"Successfully retrieved {dtos.Count()} TaskConfigurationDtos");
                return OperationResult<List<TaskConfigurationDto>>.SuccessResult(dtos);
            }
            catch (Exception ex)
            {
                appLogger.LogInfo($"Failed to retrieve TaskConfigurations: {ex.Message}");
                return OperationResult<List<TaskConfigurationDto>>.FailureResult($"Failed to retrieve TaskConfigurations: {ex.Message}");
            }
        }


        public async Task<OperationResult<TaskConfiguration>> SaveAsync(TaskConfigurationDto dto)
        {
            if (dto == null)
            {
                appLogger.LogError("TaskConfigurationDto cannot be null");
                return OperationResult<TaskConfiguration>.FailureResult("DTO cannot be null.");
            }
            var shapeImages = dto.TaskConfigurationShapeImageDtos.Select(MapToDomain).ToList();

            var entity = taskConfigurationFactory.Create(
                dto.TaskConfigurationDtoId, dto.Nr, dto.Description, dto.HexBackgroundColor,
                dto.Rows, dto.Columns, shapeImages,
                dto.SolutionColumn, dto.SolutionRow, dto.GridComplexityBaselineSize,
                dto.SolutionShapeImageDtoId, dto.EnableAnimation, dto.ComplexityScore, dto.MunznerRankingCsv
            );

            try
            {
                var saved = await repository.CreateAsync(entity);
                appLogger.LogInfo($"TaskConfiguration successfully saved with id {saved.Id}");
                return OperationResult<TaskConfiguration>.SuccessResult(saved);
            }
            catch (Exception ex)
            {
                appLogger.LogFatal("Failed to save task configuration: " + ex.Message);
                return OperationResult<TaskConfiguration>.FailureResult("Failed to save task configuration: " + ex.Message);
            }
        }

        public async Task<OperationResult> UpdateAsync(TaskConfigurationDto dto)
        {
            if (dto == null)
            {
                appLogger.LogError("TaskConfigurationDto cannot be null");
                return OperationResult.FailureResult("DTO cannot be null.");
            }

            try
            {
                var entity = await repository.GetSingleAsync(dto.TaskConfigurationDtoId);
                if (entity == null)
                {
                    appLogger.LogError("TaskConfTaskConfiguration with ID {dto.TaskConfigurationDtoId} not found.");
                    return OperationResult.FailureResult($"TaskConfiguration with ID {dto.TaskConfigurationDtoId} not found.");
                }
                entity.Nr = dto.Nr;
                entity.Description = dto.Description;
                entity.HexBackgroundColor = dto.HexBackgroundColor;
                entity.Rows = dto.Rows;
                entity.Columns = dto.Columns;
                entity.SolutionShapeImageId = dto.SolutionShapeImageDtoId;
                entity.GridComplexityBaselineSize = dto.GridComplexityBaselineSize;
                entity.EnableAnimation = dto.EnableAnimation;
                entity.ComplexityScore = dto.ComplexityScore;
                entity.MunznerRankingCsv = dto.MunznerRankingCsv;
                var updated = await repository.UpdateAsync(entity);
                if (updated)
                {
                    appLogger.LogInfo($"Successfully updated TaskConfTaskConfiguration with ID {dto.TaskConfigurationDtoId}.");
                }
                else
                {
                    appLogger.LogError($"Error updating TaskConfTaskConfiguration with ID {dto.TaskConfigurationDtoId}.");
                }


                return updated
                    ? OperationResult.SuccessResult()
                    : OperationResult.FailureResult("Update failed.");
            }
            catch (Exception ex)
            {
                appLogger.LogFatal("Error updating task configuration: " + ex.Message);
                return OperationResult.FailureResult("Error updating task configuration: " + ex.Message);
            }
        }

        public async Task<OperationResult> DeleteAsync(Guid id)
        {
            try
            {
                var entity = await repository.GetSingleAsync(id);
                if (entity == null)
                {
                    appLogger.LogError($"Entity with ID {id} was not found.");
                    return OperationResult.FailureResult($"Entity with ID {id} was not found.");
                }
                var deleted = await repository.DeleteAsync(entity);
                if (deleted)
                {
                    appLogger.LogInfo($"Successfully deleted TaskConfTaskConfiguration with ID {id}.");
                }
                else
                {
                    appLogger.LogError($"Error deleting TaskConfTaskConfiguration with ID {id}.");
                }
                return deleted
                    ? OperationResult.SuccessResult()
                    : OperationResult.FailureResult("Deletion failed.");
            }
            catch (Exception ex)
            {
                appLogger.LogFatal($"Error deleting TaskConfiguration {ex.Message}");
                return OperationResult.FailureResult("Error deleting task configuration: " + ex.Message);
            }
        }

        private TaskConfigurationShapeImage MapToDomain(TaskConfigurationShapeImageDto dto)
        {
            return new TaskConfigurationShapeImage
            {
                Id = dto.TaskConfigurationShapeImageDtoId,
                ShapeImageId = dto.ShapeImageDtoId,
                TaskConfigurationId = dto.TaskConfigurationDtoId
            };
        }
    }
}
