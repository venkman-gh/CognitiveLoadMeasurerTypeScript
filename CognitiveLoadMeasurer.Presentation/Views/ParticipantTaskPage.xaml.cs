using CognitiveLoadMeasurer.Presentation.Platforms.Windows;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.Presentation.ViewModels;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.Presentation.Views;

public partial class ParticipantTaskPage : ContentPage
{

    public ParticipantTaskViewModel ViewModel { get; set; } //This is public because we cache this page via PageCacheService
    private readonly IAnimationService animationService;
    private bool isPressed;


    public ParticipantTaskPage(
        ParticipantTaskViewModel participantTaskViewModel, 
        IAnimationService animationService
        )   
    {
        InitializeComponent();
        ViewModel = participantTaskViewModel;

        this.animationService=animationService;
        BindingContext = ViewModel;

    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ParticipantTaskViewModel viewModel)
        {
            viewModel.Initialize();
            if (ViewModel.CachedGrid != null)
            {
                await viewModel.eyeTrackerControlPanelViewModel.UpdateStatusAsync();
                ImagesGrid.Children.Clear();
                ImagesGrid.Children.Add(ViewModel.CachedGrid);
                StartAnimations(); //  Start animations only when the page is shown
            }

        }
    }



    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        animationService.StopAllAnimations();
    }




    public void StartAnimations()
    {
        if (ViewModel.CachedGrid == null) return;

        foreach (var child in ViewModel.CachedGrid.Children)
        {
            if (child is Border border && border.Content is Image image
                && image.BindingContext is TaskConfigurationShapeImageDto taskConfigShapeImageDto)
            {
                if (taskConfigShapeImageDto.RotationSpeed > 0 && ViewModel.TaskConfigurationDto.EnableAnimation)
                {
                    int row = Grid.GetRow(border);
                    int col = Grid.GetColumn(border);

                    if (taskConfigShapeImageDto.UseOrbit)
                    {
                        animationService.StartOrbitAnimation(image, taskConfigShapeImageDto.RotationSpeed,
                            taskConfigShapeImageDto.RotateClockwise, rowHeight: 100, col, row);
                    }
                    else
                    {
                        animationService.StartRotationAnimation(image, taskConfigShapeImageDto.RotationSpeed,
                            taskConfigShapeImageDto.RotateClockwise);
                    }
                }
            }
        }
    }


    private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
    {
        if (!isPressed)
        {
            isPressed = true;
            await CenterCircle.ScaleTo(0.8, 150);
            await CenterCircle.ScaleTo(1.0, 150);
            await ViewModel.StartActivityAsync();
            isPressed = false;
        }

    }

}

