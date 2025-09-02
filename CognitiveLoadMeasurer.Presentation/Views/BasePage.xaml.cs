using CognitiveLoadMeasurer.Presentation.ViewModels;

namespace CognitiveLoadMeasurer.Presentation.Views
{

    public partial class BasePage : ContentPage
    {
        private readonly BaseViewModel baseViewModel;


        public BasePage(BaseViewModel baseViewModel) 
        {
            InitializeComponent();
            this.baseViewModel = baseViewModel;
            BindingContext = baseViewModel;
        }

        protected override void OnSizeAllocated(double width, double height)
        {
            base.OnSizeAllocated(width, height);

            if (BindingContext is BaseViewModel viewModel)
            {
                viewModel.UpdateScreenSize(width, height);
            }
        }


        // Due to a bug with MenuBar in MVVM (at least I think) we could navigate from a menubar flyout item to a page, navigate back, but not navigate again. The RelayCommand is never triggered the second time, until you manually change pages
        // For this reason Code-Behind handlers are chosen over viewmodel commands
        private async void MenuBarGoToSettingsPage_Clicked(object sender, EventArgs e)
        {
            if (BindingContext is BaseViewModel viewModel)
            {
                await viewModel.GoToGeneralSettings();
            }
        }

        private async void MenuBarGoToEmotivSettings_Clicked(object sender, EventArgs e)
        {
            if (BindingContext is BaseViewModel viewModel)
            {
                await viewModel.GoToEmotivSettings();
            }
        }

        private async void MenuBarGoToEyeTrackerSettings_Clicked(object sender, EventArgs e)
        {
            if (BindingContext is BaseViewModel viewModel)
            {
                await viewModel.GoToEyeTrackerSettings();
            }
        }
    }
}