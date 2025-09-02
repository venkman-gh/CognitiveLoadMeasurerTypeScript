using CognitiveLoadMeasurer.Presentation.ViewModels.MenuBar;

namespace CognitiveLoadMeasurer.Presentation.Views.MenuBar;

public partial class GeneralSettingsPage : ContentPage
{
    private readonly GeneralSettingsViewModel settingsViewModel;

    public GeneralSettingsPage(GeneralSettingsViewModel settingsViewModel)
	{
		InitializeComponent();
        this.settingsViewModel=settingsViewModel;
        BindingContext = settingsViewModel;
    }


    private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        if (sender is Slider slider && slider.BindingContext is GeneralSettingsViewModel viewModel)
        {
            viewModel.UpdateAppWidth();
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is GeneralSettingsViewModel viewModel)
        {
            viewModel.GetAppOutputFolderPath();
        }
    }
}