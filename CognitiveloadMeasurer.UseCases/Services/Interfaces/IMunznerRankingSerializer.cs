using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveloadMeasurer.UseCases.Services.Interfaces
{
    public interface IMunznerRankingSerializer
    {
        string Serialize(List<MunznerRanking> rankings, string separator = "|");
        List<MunznerRanking> Deserialize(string input, string separator = "|");
    }

}
