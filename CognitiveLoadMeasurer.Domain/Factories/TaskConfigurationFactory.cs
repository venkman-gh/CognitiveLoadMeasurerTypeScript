using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Interfaces;

namespace CognitiveLoadMeasurer.UseCases.Factories
{
    public class TaskConfigurationFactory : ITaskConfigurationFactory
    {
        /// <summary>
        /// Creates a TaskConfiguration with the specified basic grid properties,
        /// the collection of shape images, and the designated solution image.
        /// </summary>
        public TaskConfiguration Create(
            Guid id,
            string nr,
            string description,
            string hexBackgroundColor,
            int rows,
            int columns,
            ICollection<TaskConfigurationShapeImage> taskConfigurationShapeImages,
            int solutionColumn,
            int solutionRow,
            int gridComplexityBaselineSize,
            Guid solutionShapeImageId,
            bool enableAnimation,
            double complexityScore,
            string  munznerRankingCsv
            )
        {
            // You may also want to pass additional parameters if needed.
            return new TaskConfiguration
            {
                Id = id,
                Nr = nr,
                Description = description,
                HexBackgroundColor = hexBackgroundColor,
                Rows = rows,
                Columns = columns,
                TaskConfigurationShapeImages = taskConfigurationShapeImages,
                SolutionColumn = solutionColumn,
                SolutionRow= solutionRow,
                GridComplexityBaselineSize = gridComplexityBaselineSize,
                SolutionShapeImageId = solutionShapeImageId,
                EnableAnimation = enableAnimation,
                ComplexityScore = complexityScore,
                MunznerRankingCsv = munznerRankingCsv

            };
        }
    }
}
