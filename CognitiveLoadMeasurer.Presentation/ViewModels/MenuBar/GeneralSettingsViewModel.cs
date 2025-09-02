using CognitiveloadMeasurer.UseCases.UseCases.MenuBar.GeneralSettingsPage.Facade;
using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CognitiveLoadMeasurer.Presentation.ViewModels.MenuBar
{
    public partial class GeneralSettingsViewModel : ObservableObject
    {
        [ObservableProperty]
        private double appWidthPercentage;
        [ObservableProperty]
        private double windowWidth;
        private readonly AppWindowService appWindowService;
        private readonly IFolderPickerService folderPickerService;
        private readonly ILocalAppSettings localAppSettings;
        private readonly IDisplayAlertDialogService displayAlertDialogService;
        private readonly IGeneralSettingsPageFacade generalSettingsPageFacade;
        [ObservableProperty]
        private string appOutputFolderPath;

        public GeneralSettingsViewModel(
            AppWindowService appWindowService, 
            IFolderPickerService folderPickerService,
            ILocalAppSettings localAppSettings,
            IDisplayAlertDialogService displayAlertDialogService,
            IGeneralSettingsPageFacade generalSettingsPageFacade
            )
        {
            AppWidthPercentage = appWindowService.AppWidthPercentage;
            WindowWidth = appWindowService.WindowWidth;
            this.appWindowService=appWindowService;
            this.folderPickerService=folderPickerService;
            this.localAppSettings=localAppSettings;
            this.displayAlertDialogService=displayAlertDialogService;
            this.generalSettingsPageFacade=generalSettingsPageFacade;
        }



        [RelayCommand]
        public void UpdateAppWidth()
        {
            appWindowService.AppWidthPercentage = AppWidthPercentage; 
            localAppSettings.SetAppWidthPercentage( AppWidthPercentage );
        }


        [RelayCommand]
        private async Task SetAppOutputFolderPath()
        {
            var folderPath = await folderPickerService.PickFolderAsync();
            if (string.IsNullOrEmpty(folderPath))
            {
                await displayAlertDialogService.DisplayAlertAsync("Warning", $"No folder picked!", "OK");
                return;
            }
            localAppSettings.SetAppOutputFolder(folderPath);
            AppOutputFolderPath = $"Your output directory: {folderPath}" ;
        }

        public string GetAppOutputFolderPath()
        {
            var output = Preferences.Default.Get("OutputFolderPath", string.Empty);
            AppOutputFolderPath = output;
            return output;
        }

        [RelayCommand]
        private async Task CopyAppLogToOutputFolderAsync()
        {

            var outputFolder = localAppSettings.GetOutputFolder();
            var result = await generalSettingsPageFacade.CopyLogToOutputFolderAsync(outputFolder);
            if (!result.Success)
            {
                await displayAlertDialogService.DisplayAlertAsync("Warning", $"No log found {result.Message}!", "OK");
                return;
            }
            await displayAlertDialogService.DisplayAlertAsync("Success", $"Logs copied to {result.Data}", "OK");
        }


    }
}
