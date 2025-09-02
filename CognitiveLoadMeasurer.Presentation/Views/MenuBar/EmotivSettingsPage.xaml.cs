using CognitiveLoadMeasurer.Presentation.ViewModels;
using CognitiveLoadMeasurer.Presentation.ViewModels.MenuBar;

namespace CognitiveLoadMeasurer.Presentation.Views.MenuBar;

public partial class EmotivSettingsPage : ContentPage
{
    private readonly EmotivSettingsViewModel emotivSettingsViewModel;

    public EmotivSettingsPage(EmotivSettingsViewModel emotivSettingsViewModel)
	{
		InitializeComponent();
        this.emotivSettingsViewModel=emotivSettingsViewModel;
        BindingContext = emotivSettingsViewModel;
    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await this.emotivSettingsViewModel.EmotivControlPanelVM.InitializeHeadsetAsync();
    }

    private void CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (BindingContext is EmotivSettingsViewModel vm)
        {
            vm.EmotivControlPanelVM.SaveSelectedStreamKeys(); 
        }
    }

}