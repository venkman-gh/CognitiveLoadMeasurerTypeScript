using CognitiveLoadMeasurer.Domain.Models;

public class TaskConfiguration : BaseEntity
{
    public string Nr { get; set; }
    public string Description { get; set; }
    public string HexBackgroundColor { get; set; }
    public int Rows { get; set; }
    public int Columns { get; set; }
    public ICollection<TaskConfigurationShapeImage> TaskConfigurationShapeImages { get; set; }
    public int SolutionRow { get; set; }
    public int SolutionColumn { get; set; }
    public int GridComplexityBaselineSize { get; set; }
    public string MunznerRankingCsv { get; set; }

    public Guid SolutionShapeImageId { get; set; }
    public ShapeImage SolutionShapeImage { get; set; }
    public bool EnableAnimation { get; set; }
    public double ComplexityScore { get; set; } // Based on grid-complexity and target position complexity and munzner ranking complexity

}
