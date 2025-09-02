using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;

namespace CognitiveLoadMeasurer.UseCases.Visualizations.Helpers
{
    public static class HistogramBinHelper
    {
        public static List<HistogramBin> GenerateBins(double maxDuration, double binSize, int maxBins)
        {
            var bins = new List<HistogramBin>();

            int rawBinCount = (int)Math.Ceiling(maxDuration / binSize);
            bool includeCatchAll = rawBinCount > maxBins;

            int binCount = includeCatchAll ? maxBins - 1 : rawBinCount;

            for (int i = 0; i < binCount; i++)
            {
                double start = i * binSize;
                double end = start + binSize;
                string label = $"{start:0}–{end:0}s";
                bins.Add(new HistogramBin(start, end, label));
            }

            if (includeCatchAll)
            {
                double start = binCount * binSize;
                string label = $">= {start:0}s";
                bins.Add(new HistogramBin(start, double.PositiveInfinity, label));
            }

            return bins;
        }
    }

}
