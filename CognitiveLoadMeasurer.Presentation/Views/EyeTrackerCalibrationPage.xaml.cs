using CognitiveLoadMeasurer.Presentation.ViewModels;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;

namespace CognitiveLoadMeasurer.Presentation.Views;

public partial class EyeTrackerCalibrationPage : BasePage
{
    private readonly EyeTrackerCalibrationViewModel eyeTrackerCalibrationViewModel;
    private readonly IAppLogger appLogger;

    public EyeTrackerCalibrationPage(EyeTrackerCalibrationViewModel eyeTrackerCalibrationViewModel, IAppLogger appLogger) : base(eyeTrackerCalibrationViewModel)
    {
        try
        {
            appLogger.LogInfo("EyeTrackerCalibrationPage constructor started");
            InitializeComponent();

            this.eyeTrackerCalibrationViewModel = eyeTrackerCalibrationViewModel;
            BindingContext = eyeTrackerCalibrationViewModel;

            appLogger.LogInfo("EyeTrackerCalibrationPage constructor completed");
        }
        catch (Exception ex)
        {
            appLogger.LogFatal($"Exception during EyeTrackerCalibrationPage construction:\n{ex}");
        }

        this.appLogger=appLogger;
    }


    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        try
        {
            appLogger.LogInfo("EyeTrackerCalibrationPage.OnNavigatedTo started");
            await eyeTrackerCalibrationViewModel.LoadDataAsync();
        }
        catch (Exception ex)
        {
            appLogger.LogFatal($"Exception in EyeTrackerCalibrationPage.OnNavigatedTo\n{ex}");
        }
    }

}