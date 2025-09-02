using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Presentation.ViewModels;

namespace CognitiveLoadMeasurer.Presentation.Views;

public partial class AllExperimentsPage : BasePage
{
    private readonly AllExperimentsViewModel allExperimentsViewModel;

    public AllExperimentsPage(AllExperimentsViewModel allExperimentsViewModel): base(allExperimentsViewModel)
	{
		InitializeComponent();
        this.allExperimentsViewModel=allExperimentsViewModel;
        BindingContext = this.allExperimentsViewModel;
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        //await allExperimentsViewModel.CreateExperiment();
        //await allExperimentsViewModel.GetResearcherAsync();
        //await allExperimentsViewModel.GetAllExperimentsAsync();
        await allExperimentsViewModel.LoadDataAsync();
      //  throw new InvalidOperationException("Intentional crash for testing logging");

    }



    private async void LvExperiments_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        var experiment = (ExperimentDto)e.Item;
        await allExperimentsViewModel.HandleItemSelectionAsync(experiment);

    }


}