using CognitiveLoadMeasurer.UseCases.Models.Dtos;


namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces
{
    public interface ITaskConfigurationDtoFactory
    {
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
        int maxGridComplexitySize,
        Guid solutionShapeImageId,
        ShapeImageDto solutionShapeImageDto,
        bool enableAnimation,
        Dictionary<Guid, ShapeImageDto> shapeImageDtos,
        string MunznerRankingCsv
    );
    }
}