using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.ViewModels;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using Tobii.Research;

public partial class EyeTrackerControlPanelViewModel : BaseViewModel
{
    [ObservableProperty] private IEyeTracker eyeTracker;
    [ObservableProperty] private bool isConnected;
    [ObservableProperty] private Color eyeTrackerStatusColor;
    [ObservableProperty] private string eyeTrackerStatusMessage;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TobiiEyeTrackerManagerNotFound))] 
    private bool tobiiEyeTrackerManagerFound;
    public bool TobiiEyeTrackerManagerNotFound => !TobiiEyeTrackerManagerFound;

    private readonly IEyeTrackerService eyeTrackerService;
    private readonly IFileDirectoryManager fileDirectoryManager;
    private readonly IDisplayAlertDialogService displayAlertDialogService;

    public EyeTrackerControlPanelViewModel(IEyeTrackerService eyeTrackerService, IFileDirectoryManager fileDirectoryManager, 
        IDisplayAlertDialogService displayAlertDialogService, AppWindowService appWindowService) : base(appWindowService)
    {
        this.eyeTrackerService=eyeTrackerService;
        this.fileDirectoryManager=fileDirectoryManager;
        this.displayAlertDialogService=displayAlertDialogService;
    }


    public async Task UpdateStatusAsync()
    {
        var (isConnected, tracker, message) = await eyeTrackerService.GetStatusAsync();

        IsConnected = isConnected;
        EyeTracker = tracker;
        EyeTrackerStatusColor = isConnected ? Colors.Green : Colors.Red;
        EyeTrackerStatusMessage = message;
    }


    public void CheckIfTobiiEyeTrackerManagerExists()
    {
        TobiiEyeTrackerManagerFound = fileDirectoryManager.FilePathExists(TobiiSettings.tobiiProEyeTrackerManagerExePath);
    }

    public async Task CalibrateEyeTrackerAsync()
    {
        await Task.Delay(300);
        if (! TobiiEyeTrackerManagerFound)
        {
            await displayAlertDialogService.DisplayAlertAsync("Error", "No EyeTracker found! Please connect the EyeTracker.", "Ok");
        }
        else
        {
            await eyeTrackerService.CalibrateAsync(EyeTracker.Address);
        }
    }

}
