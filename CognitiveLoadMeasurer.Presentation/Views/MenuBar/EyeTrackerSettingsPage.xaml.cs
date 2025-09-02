using CognitiveLoadMeasurer.Presentation.ViewModels.MenuBar;

namespace CognitiveLoadMeasurer.Presentation.Views.MenuBar;

public partial class EyeTrackerSettingsPage : ContentPage
{
    private readonly EyeTrackerSettingsViewModel eyeTrackerSettingsViewModel;

    public EyeTrackerSettingsPage(EyeTrackerSettingsViewModel eyeTrackerSettingsViewModel)
	{
        InitializeComponent();
        this.eyeTrackerSettingsViewModel=eyeTrackerSettingsViewModel;
        BindingContext = this.eyeTrackerSettingsViewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await eyeTrackerSettingsViewModel.LoadDataAsync();

    }
    private async void CheckBoxVisualization_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (BindingContext is EyeTrackerSettingsViewModel viewModel)
        {
            await viewModel.OnSelectionChangedAsync();
        }
    }

  



}