using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Factories.Interfaces
{
    public interface ITaskConfigurationFactory
    {
        TaskConfiguration Create(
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
                  string munznerRankingCsv
            );
    }
}
