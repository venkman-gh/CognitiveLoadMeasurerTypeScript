using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Presentation.ViewModels;

namespace CognitiveLoadMeasurer.Presentation.Views;

public partial class AllShapeImagesPage : BasePage
{
    private readonly AllShapeImagesViewModel allShapeImagesViewModel;

    public AllShapeImagesPage(AllShapeImagesViewModel allShapeImagesViewModel ): base(allShapeImagesViewModel)
	{
		InitializeComponent();
        this.allShapeImagesViewModel=allShapeImagesViewModel;
        BindingContext = this.allShapeImagesViewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is AllShapeImagesViewModel viewModel)
        {
            viewModel.LoadDataAsync();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        if (BindingContext is AllShapeImagesViewModel viewModel)
        {
            viewModel.IsEnabledSave = false;
        }
    }

    //private async void RankingPicker_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (sender is Picker rankingPicker &&
    //        rankingPicker.BindingContext is ShapeImageDto shapeImageDto &&
    //        rankingPicker.SelectedItem is MunznerRankingMetadata metadata &&
    //        BindingContext is AllShapeImagesViewModel viewModel)
    //    {
    //        shapeImageDto.MunznerRanking = metadata.Value;
    //        await viewModel.UpdateShapeImageAsync(shapeImageDto);
    //    }
    //}

  
}