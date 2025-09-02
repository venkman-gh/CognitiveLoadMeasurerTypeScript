using CognitiveLoadMeasurer.Presentation.Views;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CognitiveLoadMeasurer.Presentation.ViewModels.MenuBar
{
    public partial class EmotivSettingsViewModel : ObservableObject
    {
        public EmotivControlPanelViewModel EmotivControlPanelVM { get; }
        [ObservableProperty]
        private bool useHeadset = false;

        public EmotivSettingsViewModel(EmotivControlPanelViewModel vm)
        {
            EmotivControlPanelVM = vm;
        }




    }
}