using CognitiveloadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveloadMeasurer.UseCases.Services
{
    public class MunznerRankingSerializer : IMunznerRankingSerializer
    {
        public string Serialize(List<MunznerRanking> rankings, string separator = "|")
        {
            return string.Join(separator, rankings.Select(r => r.ToString()));
        }

        public List<MunznerRanking> Deserialize(string input, string separator = "|")
        {
            return input?
                .Split(separator, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => Enum.Parse<MunznerRanking>(s.Trim(), ignoreCase: true))
                .ToList()
                ?? new List<MunznerRanking>();
        }
    }

}
