using CognitiveLoadMeasurer.Presentation.ViewModels;

namespace CognitiveLoadMeasurer.Presentation.Views;

public partial class StartPage : BasePage
{
    private readonly StartViewModel startViewModel;

    public StartPage(StartViewModel startViewModel) : base(startViewModel)
    {
        InitializeComponent();
        this.startViewModel=startViewModel;
        BindingContext =startViewModel;

    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
    }

    private async void OnShapeTapped_shape(object sender, EventArgs e)
    {
        if (sender is Image image)
        {
            await image.ScaleTo(1.2, 300, Easing.CubicInOut);
            await image.ScaleTo(1.0, 300, Easing.CubicInOut);
            await startViewModel.GoToAllShapeImagesPageAsync();
        }
    }

    private async void OnShapeTapped_person(object sender, EventArgs e)
    {
        if (sender is Image image)
        {
            await image.ScaleTo(1.2, 300, Easing.CubicInOut);
            await image.ScaleTo(1.0, 300, Easing.CubicInOut);
            await startViewModel.GoToAllResearchersPageAsync();
        }
    }
}