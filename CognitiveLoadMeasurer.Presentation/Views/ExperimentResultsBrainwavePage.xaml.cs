using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Presentation.ViewModels;

namespace CognitiveLoadMeasurer.Presentation.Views;

public partial class ExperimentResultsBrainwavePage : BasePage
{
    private Guid experimentId;

    public ExperimentResultsBrainwavePage(ExperimentResultsBrainwaveViewModel experimentResultsBrainwaveViewModel) : base(experimentResultsBrainwaveViewModel)
    {

		InitializeComponent();
        BindingContext = experimentResultsBrainwaveViewModel;

    }

    public async Task InitializeAsync(Guid expId)
    {
        this.experimentId = expId;
        if (BindingContext is ExperimentResultsBrainwaveViewModel viewModel)
        {
            viewModel.experimentId = expId;
            await viewModel.LoadDataAsync(experimentId);
        }
    }

}