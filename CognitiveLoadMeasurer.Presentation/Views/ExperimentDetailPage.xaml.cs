using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.ViewModels;

namespace CognitiveLoadMeasurer.Presentation.Views;
public partial class ExperimentDetailPage : BasePage
{
    private readonly ExperimentDetailViewModel experimentDetailViewModel;
    private readonly AppWindowService appWindowService;

    public ExperimentDetailPage(
        ExperimentDetailViewModel experimentDetailViewModel,
        AppWindowService appWindowService
    ) : base(experimentDetailViewModel)
    {
        var logPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "maui_page_ctor.log");

        try
        {
            File.AppendAllText(logPath, $"[{DateTime.Now}] Page constructor start\n");

            InitializeComponent();

            this.experimentDetailViewModel = experimentDetailViewModel;
            this.appWindowService = appWindowService;
            BindingContext = this.experimentDetailViewModel;

            File.AppendAllText(logPath, $"[{DateTime.Now}] Page constructor success\n");
        }
        catch (Exception ex)
        {
            File.AppendAllText(logPath, $"[{DateTime.Now}] Page constructor crash: {ex}\n");
            throw;
        }
    }


    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        _ = SafeLoadDataAsync();

        if (BindingContext is ExperimentDetailViewModel viewModel)
        {
            viewModel.ExitFullScreen();
        }
    }





    private async Task SafeLoadDataAsync()
    {
        var logPath = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "maui_vm-loaddata.log");

            try
            {
            // double usableAppHeight = appWindowService.GetUsableWindowHeight(this);
            double usableAppHeight = appWindowService.GetFullScreenHeight();
            await experimentDetailViewModel.LoadDataAsync(usableAppHeight);
        }
        catch (TaskCanceledException ex)
        {
            System.Diagnostics.Debug.WriteLine("Data load was canceled.");
            File.AppendAllText(logPath, $"[{DateTime.Now}] {ex.Message}\n");

        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Unexpected error: {ex.Message}");
            File.AppendAllText(logPath, $"[{DateTime.Now}] {ex.Message}\n");

        }
    }


    private void OnSwitchToggled(object sender, ToggledEventArgs e)
    {
       experimentDetailViewModel.OnSwitchToggled(e.Value);
    }
}
