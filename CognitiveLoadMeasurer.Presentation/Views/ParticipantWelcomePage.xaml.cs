using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.Presentation.ViewModels;
using System.Diagnostics;

namespace CognitiveLoadMeasurer.Presentation.Views;

public partial class ParticipantWelcomePage : ContentPage
{
    private readonly ParticipantWelcomeViewModel participantWelcomeViewModel;
    private readonly AppWindowService appWindowService;
    private bool isPressed;

    public ParticipantWelcomePage(ParticipantWelcomeViewModel participantWelcomeViewModel, AppWindowService appWindowService)
	{
		InitializeComponent();
        this.participantWelcomeViewModel=participantWelcomeViewModel;
        this.appWindowService=appWindowService;
        BindingContext = participantWelcomeViewModel;

    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();
       // double usableAppHeight = appWindowService.GetUsableWindowHeight(this);
        double usableAppHeight = appWindowService.GetFullScreenHeight();
        await participantWelcomeViewModel.LoadDataAsync(usableAppHeight);
        participantWelcomeViewModel.EnterFullScreen();

    }




    protected override void OnDisappearing()
    {
        base.OnDisappearing();
    }



    private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
    {
        try
        {
            if(!isPressed)
            {
                isPressed = true;
                await CenterCircle.ScaleTo(0.8, 300); // Scale down
                await CenterCircle.ScaleTo(1.0, 300); // Scale back up
                await participantWelcomeViewModel.StartNextTaskAsync();
                isPressed = false;
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
        }
    }

}

