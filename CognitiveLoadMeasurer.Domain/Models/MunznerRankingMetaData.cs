namespace CognitiveLoadMeasurer.Domain.Models
{
    public class MunznerRankingMetadata
    {
        public MunznerRanking Value { get; set; }
        public string Name { get; set; }
        public string DisplayName => $"{Name} {Rank}"; 
        public int Rank { get; set; } // Used for complexity calculations
        public int DisplayOrder { get; set; } // Used for UI ordering

        public MunznerRankingMetadata(MunznerRanking value, string name, int rank, int displayOrder)
        {
            Value = value;
            Name = name;
            Rank = rank;
            DisplayOrder = displayOrder;
        }
    }
}
