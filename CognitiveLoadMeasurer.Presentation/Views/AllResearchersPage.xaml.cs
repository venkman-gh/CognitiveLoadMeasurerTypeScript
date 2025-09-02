using CognitiveLoadMeasurer.Presentation.ViewModels;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.Presentation.Views;

public partial class AllResearchersPage : BasePage
{
    private readonly AllResearchersViewModel allResearchersViewModel;
    
    public AllResearchersPage(AllResearchersViewModel allResearchersViewModel): base(allResearchersViewModel)
	{
		InitializeComponent();
        this.allResearchersViewModel=allResearchersViewModel;
        BindingContext = this.allResearchersViewModel;
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        await allResearchersViewModel.LoadDataAsync();
    }

    private async void LVResearchers_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        var researcher = (ResearcherDto)e.Item;
        await allResearchersViewModel.HandleItemSelectionAsync(researcher);
        // Deselect the item
        ((ListView)sender).SelectedItem = null;

    }

    // dit is om te testen waarom de stack niet goed werkt
    protected override void OnAppearing()
    {
        base.OnAppearing();
    }
}