using CognitiveloadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.Domain.Helpers;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos
{
    public class TaskConfigurationDtoFactory : ITaskConfigurationDtoFactory
    {
        private readonly IMunznerRankingSerializer munznerRankingSerializer;

        public TaskConfigurationDtoFactory(IMunznerRankingSerializer munznerRankingSerializer)
        {
            this.munznerRankingSerializer=munznerRankingSerializer;
        }

        public TaskConfigurationDto Create(
            Guid id,
            string nr,
            string description,
            string hexBackgroundColor,
            int rows,
            int columns,
            ICollection<TaskConfigurationShapeImageDto> taskConfigurationShapeImageDtos,
            int solutionColumn,
            int solutionRow,
            int maxGridComplexitySize, //This value is used to calculate "how complex" a grid is considered. For instance, a 5x5 = 25 grid is easier to so solve a task in then in 10x10.
            Guid solutionShapeImageId,
            ShapeImageDto solutionShapeImageDto,
            bool enableAnimation,
            Dictionary<Guid, ShapeImageDto> shapeImageDtos,
            string munznerRankingCsv
            
        )
        {

            var munznerEnums = munznerRankingSerializer.Deserialize(munznerRankingCsv);
            var taskConfigurationDto = new TaskConfigurationDto
            {
                TaskConfigurationDtoId = id,
                Nr = nr,
                Description = description,
                HexBackgroundColor = hexBackgroundColor,
                Rows = rows,
                Columns = columns,
                TaskConfigurationShapeImageDtos = taskConfigurationShapeImageDtos,
                SolutionColumn = solutionColumn,
                SolutionRow = solutionRow,
                GridComplexityBaselineSize = maxGridComplexitySize,
                SolutionShapeImageDtoId = solutionShapeImageId,
                SolutionShapeImageDto = solutionShapeImageDto,
                EnableAnimation = enableAnimation,
                ComplexityScore = CalculateComplexityScore(
                    rows,
                    columns,
                    solutionRow,
                    solutionColumn,
                    maxGridComplexitySize,
                    munznerEnums),
                MunznerRankingCsv = munznerRankingCsv
            };

            foreach (var child in taskConfigurationShapeImageDtos)
            {
                child.TaskConfigurationDto = taskConfigurationDto;
            }

            return taskConfigurationDto;
        }


        // Complexity is based on grid size, location of the solution iamge and munzner ranking (which is defined by the solution image)
        // Time is not included here but used for validating the hypothesis "Tasks with higher computed ComplexityScore will result in longer response times."
        private double CalculateComplexityScore(
       int rows,
       int columns,
       int solutionRow,
       int solutionColumn,
       int maxGridComplexitySize,
       List<MunznerRanking> munznerRankings)
        {
            if (rows <= 0 || columns <= 0 || maxGridComplexitySize <= 0 || munznerRankings == null || !munznerRankings.Any())
                return 0;

            // 1. Grid complexity: size relative to max
            var gridSize = rows * columns;
            var gridComplexity = (double)gridSize / maxGridComplexitySize;

            // 2. Position complexity: distance from center
            var centerRow = (rows - 1) / 2.0;
            var centerCol = (columns - 1) / 2.0;

            var distanceFromCenter = Math.Sqrt(
                Math.Pow(solutionRow - centerRow, 2) +
                Math.Pow(solutionColumn - centerCol, 2));

            var maxDistance = Math.Sqrt(Math.Pow(centerRow, 2) + Math.Pow(centerCol, 2));

            var positionComplexity = maxDistance > 0
                ? distanceFromCenter / maxDistance
                : 0;

            // 3. Encoding complexity: average rank normalized to max rank
            var allMetadata = MunznerRankingHelper.All;
            var maxRank = allMetadata.Max(m => m.Rank);

            var averageRank = munznerRankings
                .Select(r => MunznerRankingHelper.GetMetadata(r).Rank)
                .DefaultIfEmpty(0)
                .Average();

            var encodingComplexity = maxRank > 0
                ? averageRank / maxRank
                : 0;

            // 4. Final weighted score
            return 0.4 * gridComplexity + 0.3 * positionComplexity + 0.3 * encodingComplexity;
        }


        //0.4	gridComplexity; Contribution from the grid size(e.g., 3×3 vs 10×10) — larger = more complex
        //0.3	positionComplexity; How far the solution cell is from the center — edge cells = more complex
        //0.3	encodingComplexity; How difficult the shape/visual encoding is (based on Munzner’s ranking)




    }

}