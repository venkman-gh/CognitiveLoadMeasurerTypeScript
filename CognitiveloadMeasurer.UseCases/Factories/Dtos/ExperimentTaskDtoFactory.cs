using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos
{
    public class ExperimentTaskDtoFactory : IExperimentTaskDtoFactory
    {
        private readonly ITaskConfigurationDtoFactory taskConfigurationDtoFactory;
        private readonly IShapeImageDtoFactory shapeImageDtoFactory;
        private readonly ITaskConfigurationShapeImageDtoFactory taskConfigurationShapeImageDtoFactory;

        public ExperimentTaskDtoFactory(ITaskConfigurationDtoFactory taskConfigurationDtoFactory, IShapeImageDtoFactory shapeImageDtoFactory, ITaskConfigurationShapeImageDtoFactory taskConfigurationShapeImageDtoFactory)
        {
            this.taskConfigurationDtoFactory = taskConfigurationDtoFactory;
            this.shapeImageDtoFactory=shapeImageDtoFactory;
            this.taskConfigurationShapeImageDtoFactory=taskConfigurationShapeImageDtoFactory;
        }

        public ExperimentTaskDto CreateBasic(Guid id, Guid experimentId, Guid taskConfigurationId)
        {
            return new ExperimentTaskDto
            {
                ExperimentTaskId = id,
                ExperimentId = experimentId,
                TaskConfigurationId = taskConfigurationId,
                TaskConfigurationDto = null
            };
        }

        public ExperimentTaskDto CreateWithTaskConfiguration(Guid id, Guid experimentId, Guid taskConfigurationId, TaskConfiguration taskConfiguration)
        {
            var shapeImageDtos = (taskConfiguration.TaskConfigurationShapeImages ?? Enumerable.Empty<TaskConfigurationShapeImage>())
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


            var tempGridComplexityBaselineSize = taskConfiguration.GridComplexityBaselineSize;


            return new ExperimentTaskDto
            {
                ExperimentTaskId = id,
                ExperimentId = experimentId,
                TaskConfigurationId = taskConfigurationId,
                TaskConfigurationDto = taskConfigurationDtoFactory.Create(
                    taskConfiguration.Id,
                    taskConfiguration.Nr,
                    taskConfiguration.Description,
                    taskConfiguration.HexBackgroundColor,
                    taskConfiguration.Rows,
                    taskConfiguration.Columns,
                    taskConfiguration.TaskConfigurationShapeImages
                        .Select(tcs => taskConfigurationShapeImageDtoFactory.Create(
                            tcs.TaskConfigurationId,
                            shapeImageDtoFactory.Create(
                                tcs.ShapeImage.Id,
                                tcs.ShapeImage.FileName,
                                tcs.ShapeImage.Data,
                                tcs.ShapeImage.FileExtension
                            ),
                            tcs.RotationSpeed,
                            tcs.RotateClockwise,
                            tcs.UseOrbit,
                            null
                        ))
                        .ToList(),
                    taskConfiguration.SolutionColumn,
                    taskConfiguration.SolutionRow,
                    tempGridComplexityBaselineSize,
                    taskConfiguration.SolutionShapeImageId,
                    shapeImageDtoFactory.Create(
                        taskConfiguration.SolutionShapeImage.Id,
                        taskConfiguration.SolutionShapeImage.FileName,
                        taskConfiguration.SolutionShapeImage.Data,
                        taskConfiguration.SolutionShapeImage.FileExtension
                    ),
                    taskConfiguration.EnableAnimation,
                    shapeImageDtos, taskConfiguration.MunznerRankingCsv
                )

            };
        }
    }
}



