using CognitiveLoadMeasurer.Presentation.ViewModels;
using CognitiveLoadMeasurer.Presentation.Views;

namespace CognitiveLoadMeasurer.Presentation.Views
{
    public partial class ResearcherDetailPage : BasePage
    {
        private readonly ResearcherDetailViewModel researcherDetailViewModel;

        public ResearcherDetailPage(ResearcherDetailViewModel researcherDetailViewModel) : base(researcherDetailViewModel)
        {
            InitializeComponent();
            this.researcherDetailViewModel=researcherDetailViewModel;
            BindingContext = this.researcherDetailViewModel;
        }

        protected override async void OnNavigatedTo(NavigatedToEventArgs args)
        {
            base.OnNavigatedTo(args);
            await researcherDetailViewModel.GetResearcher();
        }

    }
}

