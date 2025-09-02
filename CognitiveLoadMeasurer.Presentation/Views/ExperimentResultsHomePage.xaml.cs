using CognitiveLoadMeasurer.Presentation.ViewModels;

namespace CognitiveLoadMeasurer.Presentation.Views;

public partial class ExperimentResultsHomePage : BasePage
{
    private readonly ExperimentResultsHomeViewModel experimentResultsHomeViewModel;
    private Guid experimentId;

    public ExperimentResultsHomePage(ExperimentResultsHomeViewModel experimentResultsHomeViewModel): base(experimentResultsHomeViewModel)
	{
		InitializeComponent();
        this.experimentResultsHomeViewModel = experimentResultsHomeViewModel;
        BindingContext = experimentResultsHomeViewModel;
    }

    public async Task InitializeAsync(Guid expId)
    {
        this.experimentId = expId;
        if (BindingContext is ExperimentResultsHomeViewModel viewModel)
        {
            viewModel.experimentId = expId;
            await viewModel.LoadDataAsync(experimentId);
        }
    }

    private async void OnExportResultsClicked(object sender, EventArgs e)
    {
      //  var path = experimentResultsHomeViewModel.SaveChartAsync(ChartContainer);
        await experimentResultsHomeViewModel.ExportResultsToCsvAsync();
    }

}