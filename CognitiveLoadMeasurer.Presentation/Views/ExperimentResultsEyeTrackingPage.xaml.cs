using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Presentation.ViewModels;
using CognitiveLoadMeasurer.Presentation.ViewModels.MenuBar;

namespace CognitiveLoadMeasurer.Presentation.Views;

public partial class ExperimentResultsEyeTrackingPage : BasePage
{
    private readonly ExperimentResultsEyeTrackingViewModel experimentResultsEyeTrackingViewModel;
    private Guid experimentId;

    public ExperimentResultsEyeTrackingPage(ExperimentResultsEyeTrackingViewModel experimentResultsEyeTrackingViewModel) :base(experimentResultsEyeTrackingViewModel) 
	{
		InitializeComponent();
        this.experimentResultsEyeTrackingViewModel=experimentResultsEyeTrackingViewModel;
        BindingContext = this.experimentResultsEyeTrackingViewModel;
    }



    public async Task InitializeAsync(Guid expId)
    {
        this.experimentId = expId;
        if (BindingContext is ExperimentResultsEyeTrackingViewModel viewModel)
        {
            viewModel.experimentId = expId;
            await viewModel.LoadDataAsync(experimentId);
        }
    }


    private async void CheckBoxVisualization_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {

        if (BindingContext is ExperimentResultsEyeTrackingViewModel viewModel)
        {
            await viewModel.OnSelectionChangedAsync();
        }
    }
}