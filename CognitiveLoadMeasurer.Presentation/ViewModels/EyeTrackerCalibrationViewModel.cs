using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{
    public partial class EyeTrackerCalibrationViewModel : BaseViewModel
    {
        [ObservableProperty]
        private bool isLoading;



        public EyeTrackerControlPanelViewModel EyeTrackerControlPanelViewModel { get; }

        private readonly IDisplayAlertDialogService displayAlertDialogService;
        private readonly IFileDirectoryManager fileDirectoryManager;
        private readonly IFolderPickerService folderPicker;
        private readonly IEyeTrackerService eyeTrackerService;
        private readonly IAppLogger _logger;

        public EyeTrackerCalibrationViewModel
        (
            IDisplayAlertDialogService displayAlertDialogService,
            IFileDirectoryManager fileDirectoryManager,
            IFolderPickerService folderPicker,
            AppWindowService appWindowService,
            IEyeTrackerService eyeTrackerService,
            EyeTrackerControlPanelViewModel eyeTrackerControlPanelViewModel,
            IAppLogger appLogger
            ) : base(appWindowService)
        {
            this.displayAlertDialogService=displayAlertDialogService;
            this.fileDirectoryManager=fileDirectoryManager;
            this.folderPicker=folderPicker;
            this.eyeTrackerService=eyeTrackerService;
            EyeTrackerControlPanelViewModel=eyeTrackerControlPanelViewModel;
            _logger=appLogger;
        }



        public async Task LoadDataAsync()
        {
            try
            {
                _logger.LogInfo("EyeTrackerCalibrationViewModel.LoadDataAsync started");
                IsLoading = true;

                EyeTrackerControlPanelViewModel.CheckIfTobiiEyeTrackerManagerExists();
                await EyeTrackerControlPanelViewModel.UpdateStatusAsync();

                _logger.LogInfo("EyeTrackerCalibrationViewModel.LoadDataAsync completed");
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in LoadDataAsync", ex);
            }
            finally
            {
                IsLoading = false;
            }
        }



        [RelayCommand]
        private async Task CalibrateEyeTracker()
        {
            await Task.Delay(200);
            _logger.LogInfo("EyeTrackerCalibrationViewModel.CalibrateEyeTracker started");

            await EyeTrackerControlPanelViewModel.CalibrateEyeTrackerAsync();
            await NavigateBackAsync();
            _logger.LogInfo("EyeTrackerCalibrationViewModel.CalibrateEyeTracker completed");

        }



        //[RelayCommand]
        //private async Task ChooseEyeTrackerManagerDirectory()
        //{
        //    EyeTrackerManagerLocation = await folderPicker.PickFolderAsync();
        //}

        private async Task NavigateBackAsync()
        {
            await Shell.Current.GoToAsync("..");
        }

    }
}
 
