using CognitiveLoadMeasurer.Presentation.Models.Charts;

namespace CognitiveLoadMeasurer.Presentation.ChartBuilders
{
    public interface IChartBuilder<in TInput>
    {
        ChartBuilderResult Build(TInput input);
    }

}
