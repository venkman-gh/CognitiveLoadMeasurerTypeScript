using CognitiveLoadMeasurer.Presentation.ViewModels;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.Presentation.Views;

public partial class AllParticipantsPage : BasePage
{
    private readonly AllParticipantsViewModel allParticipantsViewModel;

    public AllParticipantsPage(AllParticipantsViewModel allParticipantsViewModel): base(allParticipantsViewModel)
	{
		InitializeComponent();
        this.allParticipantsViewModel=allParticipantsViewModel;
        BindingContext = this.allParticipantsViewModel;
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        await allParticipantsViewModel.LoadDataAsync();
    }

    private async void LVParticipants_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        var participant = (ParticipantDto)e.Item;
        await allParticipantsViewModel.HandleItemSelectionAsync(participant);
        // Deselect the item
        ((ListView)sender).SelectedItem = null;

    }
}