using CognitiveLoadMeasurer.Presentation.Helpers;
using OperationResult = CognitiveLoadMeasurer.Domain.Models.OperationResult<string>;

namespace CognitiveLoadMeasurer.Presentation.Controls
{
    public abstract class BaseChartView : ContentView
    {
        public static readonly BindableProperty ChartLabelProperty = BindableProperty.Create(
            nameof(ChartLabel), typeof(string), typeof(BaseChartView), default(string));

        public string ChartLabel
        {
            get => (string)GetValue(ChartLabelProperty);
            set => SetValue(ChartLabelProperty, value);
        }

        public async Task<OperationResult> ExportAsync(string folderPath)
        {
            string safeLabel = string.IsNullOrWhiteSpace(ChartLabel) ? "Chart" : ChartLabel.Replace(" ", "_");
            string fileName = $"{safeLabel}.png";
            return await this.CaptureAndSaveAsPngAsync(folderPath, fileName);
        }
    }
}
