using CognitiveLoadMeasurer.Presentation.ViewModels;

namespace CognitiveLoadMeasurer.Presentation.Views;

public partial class ExperimentResultsPage 
{
    private readonly ExperimentResultsViewModel experimentResultsViewModel;
    private readonly ExperimentResultsHomePage home;
    private readonly ExperimentResultsChartsPage charts;
    private readonly ExperimentResultsEyeTrackingPage eyeTracking;
    private readonly ExperimentResultsBrainwavePage brainwaves;
    private readonly ExperimentResultsCombinedPage combined;

    public ExperimentResultsPage(
        ExperimentResultsViewModel experimentResultsViewModel,
        ExperimentResultsHomePage home,
        ExperimentResultsChartsPage charts,
        ExperimentResultsEyeTrackingPage eyeTracking,
        ExperimentResultsBrainwavePage brainwaves,
        ExperimentResultsCombinedPage combined
        )
	{
		InitializeComponent();
        this.experimentResultsViewModel=experimentResultsViewModel;
        this.home=home;
        this.charts=charts;
        this.eyeTracking=eyeTracking;
        this.brainwaves=brainwaves;
        this.combined=combined;
        BindingContext = this.experimentResultsViewModel;
        // When using <views:SomePage /> inside XAML (like in a TabbedPage), the MAUI XAML parser instantiates the page directly, bypassing injected dependecies and thus, requiring a parameterless constructor
        this.Children.Add(home);
        this.Children.Add(charts);
        this.Children.Add(eyeTracking);
        this.Children.Add(brainwaves);
        this.Children.Add(combined);

       // home.IconImageSource = "table_puzzle_stopwatch_small.png";
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        var experimentId = experimentResultsViewModel.ExperimentId;
        await home.InitializeAsync(experimentId);
        await charts.InitializeAsync(experimentId);
        await eyeTracking.InitializeAsync(experimentId);
        await brainwaves.InitializeAsync(experimentId);
        //await combined.InitializeAsync(experimentId);


    }
}