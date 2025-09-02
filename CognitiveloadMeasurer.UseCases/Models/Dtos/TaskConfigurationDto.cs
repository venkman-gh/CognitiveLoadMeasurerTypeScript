using CognitiveLoadMeasurer.Domain.Helpers;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.Models.Dtos
{
    public partial class TaskConfigurationDto
    {
        public Guid TaskConfigurationDtoId { get; set; }
        public string Nr { get; set; }
        public string Description { get; set; }
        public string HexBackgroundColor { get; set; }
        public int Rows { get; set; }
        public int Columns { get; set; }
        public ICollection<TaskConfigurationShapeImageDto> TaskConfigurationShapeImageDtos { get; set; }
        public int SolutionRow { get; set; }
        public int SolutionColumn { get; set; }
        public int GridComplexityBaselineSize { get; set; }

        public Guid SolutionShapeImageDtoId { get; set; }
        public ShapeImageDto SolutionShapeImageDto { get; set; }
     //   public double TaskDifficulty { get; set; }
        public bool EnableAnimation { get; set; } = false;

        public double ComplexityScore { get; set; } // Based on grid-complexity and target position complexity and munzner ranking complexity
        public string MunznerRankingCsv { get; set; }

        //public MunznerRankingMetadata SelectedRankingMetadata
        //{
        //    get => MunznerRankingHelper.GetMetadata(MunznerRanking);
        //    set
        //    {
        //        if (value != null)
        //            MunznerRanking = value.Value;
        //    }
        //}


    }
}
