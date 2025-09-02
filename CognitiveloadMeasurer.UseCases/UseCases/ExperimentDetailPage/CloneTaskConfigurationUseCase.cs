using CognitiveloadMeasurer.UseCases.UseCases.ExperimentDetailPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.ExperimentDetailPage
{
    public class CloneTaskConfigurationUseCase: ICloneTaskConfigurationUseCase
    {
        private readonly ITaskConfigurationDtoFactory taskConfigurationDtoFactory;
        private readonly ITaskConfigurationShapeImageDtoFactory taskConfigurationShapeImageDtoFactory;

        public CloneTaskConfigurationUseCase(ITaskConfigurationDtoFactory taskConfigurationDtoFactory, ITaskConfigurationShapeImageDtoFactory taskConfigurationShapeImageDtoFactory)
        {
            this.taskConfigurationDtoFactory=taskConfigurationDtoFactory;
            this.taskConfigurationShapeImageDtoFactory=taskConfigurationShapeImageDtoFactory;
        }

        public async Task<OperationResult<TaskConfigurationDto>> ExecuteAsync(TaskConfigurationDto tDto)
        {
            Random rnd = new();
            int solutionColumn = rnd.Next(tDto.Columns);
            int solutionRow = rnd.Next(tDto.Rows);

            var clonedShapeImageLinks = tDto.TaskConfigurationShapeImageDtos
                .Select(x => taskConfigurationShapeImageDtoFactory.Create(Guid.NewGuid(), x.ShapeImageDto, x.RotationSpeed, x.RotateClockwise, x.UseOrbit, x.TaskConfigurationDto))
                .ToList();

            var tcDto = taskConfigurationDtoFactory.Create(
                Guid.NewGuid(),
                tDto.Nr,
                tDto.Description,
                tDto.HexBackgroundColor,
                tDto.Rows,
                tDto.Columns,
                clonedShapeImageLinks,
                solutionColumn,
                solutionRow,
                tDto.GridComplexityBaselineSize,
                tDto.SolutionShapeImageDtoId,
                tDto.SolutionShapeImageDto,
                tDto.EnableAnimation,
                GetShapeImageDtos(clonedShapeImageLinks).Data,
                tDto.MunznerRankingCsv
            );

            return OperationResult<TaskConfigurationDto>.SuccessResult(tcDto);
        }

        private OperationResult<Dictionary<Guid, ShapeImageDto>> GetShapeImageDtos(IEnumerable<TaskConfigurationShapeImageDto> taskConfigurationShapeImageDtos)
        {
            var result = taskConfigurationShapeImageDtos
                .Where(tcs => tcs.ShapeImageDto != null)
                .GroupBy(tcs => tcs.ShapeImageDto!.ShapeImageDtoId) // avoid duplicates
                .Select(g => g.First())
                .ToDictionary(
                    tcs => tcs.ShapeImageDto!.ShapeImageDtoId,
                    tcs => tcs.ShapeImageDto!
                );

            return OperationResult<Dictionary<Guid, ShapeImageDto>>.SuccessResult(result);
        }

    }
}
