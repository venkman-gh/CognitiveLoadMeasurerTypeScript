using CognitiveLoadMeasurer.Presentation.Controls;
using CognitiveLoadMeasurer.Presentation.Services.Dialogs;
using CognitiveLoadMeasurer.Presentation.ViewModels;

namespace CognitiveLoadMeasurer.Presentation.Views;

public partial class ExperimentResultsChartsPage : BasePage
{
    private Guid experimentId;
    private readonly ExperimentResultsChartsViewModel experimentResultsChartsViewModel;

    public ExperimentResultsChartsPage(ExperimentResultsChartsViewModel experimentResultsChartsViewModel): base(experimentResultsChartsViewModel)
	{
		InitializeComponent();
        this.experimentResultsChartsViewModel=experimentResultsChartsViewModel;
        BindingContext = experimentResultsChartsViewModel;
    }

    public async Task InitializeAsync(Guid expId)
    {
        this.experimentId = expId;
        if (BindingContext is ExperimentResultsChartsViewModel viewModel)
        {
            viewModel.experimentId = expId;
            await viewModel.LoadDataAsync(experimentId);
        }
    }


    private async void OnExportChartsClicked(object sender, EventArgs e)
    {
        await experimentResultsChartsViewModel.SaveChartAsync(Charts);
     
    }

}








