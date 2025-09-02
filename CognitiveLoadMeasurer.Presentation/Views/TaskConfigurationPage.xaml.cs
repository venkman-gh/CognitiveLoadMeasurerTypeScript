using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Presentation.Controls;
using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.Presentation.ViewModels;
using CognitiveLoadMeasurer.Presentation.Views;

namespace CognitiveLoadMeasurer.Presentation.Views
{
    public partial class TaskConfigurationPage : BasePage
    {
        private readonly TaskConfigurationViewModel taskConfigurationViewModel;
        private readonly AppWindowService appWindowService;

        public TaskConfigurationPage(TaskConfigurationViewModel taskConfigurationViewModel, AppWindowService appWindowService) : base(taskConfigurationViewModel)
        {
            InitializeComponent();
            this.taskConfigurationViewModel=taskConfigurationViewModel;
            this.appWindowService=appWindowService;
            BindingContext = taskConfigurationViewModel;
        }

        protected override async void OnNavigatedTo(NavigatedToEventArgs args)
        {
            base.OnNavigatedTo(args);
            //  var appHeight = appWindowService.GetUsableWindowHeight(this);
           // await taskConfigurationViewModel.LoadDataAsync(appHeight);
            await taskConfigurationViewModel.LoadDataAsync();
        }

        private void ColorPicker_PickedColorChanged(object sender, PickedColorChangedEventArgs e)
        {
            string selectedColorHex = e.NewPickedColorValue.ToHex();
            taskConfigurationViewModel.HexBackgroundColor = selectedColorHex;

        }

        private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
        {
            MyColorPicker.IsVisible = !MyColorPicker.IsVisible;
            EntryHexColor.IsVisible = !EntryHexColor.IsVisible;
        }

    
    }

}

