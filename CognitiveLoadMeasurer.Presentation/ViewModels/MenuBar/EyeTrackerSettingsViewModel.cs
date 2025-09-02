using CognitiveloadMeasurer.UseCases.UseCases.MenuBar.EyeTrackerSettingsPage.Facade;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace CognitiveLoadMeasurer.Presentation.ViewModels.MenuBar
{
    public partial class EyeTrackerSettingsViewModel : ObservableObject
    {

        [ObservableProperty]
        private string tobiiProEyeTrackerManagerPath;
        [ObservableProperty]
        private GazeFilterOptions gazeFilterOptions = new();
        public ObservableCollection<VisualizationSelectionDto> VisualizationSelectionDtos { get; } = new ObservableCollection<VisualizationSelectionDto>();
        [ObservableProperty]
        private bool isConfigureEyeMovementsEnabled;


        [ObservableProperty]
        private bool isScanpathSelected;
        [ObservableProperty]
        private bool recreateFixationsJson;
        [ObservableProperty]
        private bool isEnabledApplyFilter = true;

        private readonly Debouncer debouncer;
        private readonly IDisplayAlertDialogService displayAlertDialogService;
        private readonly ILocalAppSettings localAppSettings;
        private readonly IFilePickerService filePickerService;
        private readonly IFolderPickerService folderPickerService;
        private readonly IEyeTrackerSettingsPageFacade eyeTrackerSettingsPageFacade;


        public EyeTrackerSettingsViewModel
        (
            Debouncer debouncer,
            IDisplayAlertDialogService displayAlertDialogService,
            ILocalAppSettings localAppSettings,
            IFilePickerService filePickerService,
            IFolderPickerService folderPickerService,
            IEyeTrackerSettingsPageFacade eyeTrackerSettingsPageFacade
        )
        {
            this.debouncer=debouncer;
            this.displayAlertDialogService=displayAlertDialogService;
            this.localAppSettings=localAppSettings;
            this.filePickerService=filePickerService;
            this.folderPickerService=folderPickerService;
            this.eyeTrackerSettingsPageFacade=eyeTrackerSettingsPageFacade;

        }

        public async Task LoadDataAsync()
        {
            TobiiProEyeTrackerManagerPath = localAppSettings.GetPathToTobiiProEyeTrackerManagerExe();
            await LoadVisualizationsAsync();
            GazeFilterOptions = GetGazeFilterOptions();
        }


        [RelayCommand]
        private async Task SetTobiiProEyeTrackerManagerPathAsync()
        {
            var allowedTypes = new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            { DevicePlatform.WinUI, new[] { ".exe" } },
        };

            var filePickerResult = await filePickerService.PickSingleFileAsync("Select the Tobii Pro EyeTracker Manager exe", allowedTypes);
            if (filePickerResult == null)
            {
                await displayAlertDialogService.DisplayAlertAsync("Warning", $"No folder picked!", "OK");
                return;
            }
            localAppSettings.SetPathToTobiiProEyeTrackerManagerExe(filePickerResult.FullPath);
            TobiiProEyeTrackerManagerPath = $"Tobbi Pro Eyetracker Manager Path: {filePickerResult.FullPath}";
        }

        private async Task LoadVisualizationsAsync()
        {
            var visSelectionDtos = await eyeTrackerSettingsPageFacade.GetSelectedVisualizationsAsync();

            MainThread.BeginInvokeOnMainThread(() =>
            {
                VisualizationSelectionDtos.Clear();
                foreach (var visSelectionDto in visSelectionDtos)
                {
                    VisualizationSelectionDtos.Add(visSelectionDto);
                }
            });
        }

        public void SaveVisualizationSelections()
        {
            eyeTrackerSettingsPageFacade.SaveVisualizationSelections(VisualizationSelectionDtos.ToList());
        }

        public async Task OnSelectionChangedAsync()
        {
            IsScanpathSelected = VisualizationSelectionDtos.Any(v => v.IsSelected && v.VisualizationDto.VisualizationType == Domain.Visualizations.Models.VisualizationType.Scanpath);
            await debouncer.DebounceAsync(async () =>
            {
                // Save the updated selections to the database
                SaveVisualizationSelections();
            }, 500); // Debounce interval: 500ms
        }

        [RelayCommand]
        private async Task CreateVisualizationsFromJsonAsync()
        {
            var selectedFolder = await folderPickerService.PickFolderAsync();
            var selectedVisuals = VisualizationSelectionDtos.ToList();

            if (string.IsNullOrWhiteSpace(selectedFolder))
            {
                await displayAlertDialogService.DisplayAlertAsync("No folder selected", "Please pick a folder containing the json with GazeData", "OK");
                return;
            }
            if (selectedVisuals == null)
            {
                await displayAlertDialogService.DisplayAlertAsync("No visualizations selected", "Please select the visualizations to create", "OK");
                return;
            }
            var results = await eyeTrackerSettingsPageFacade.CreateVisualizationsFromJson(selectedFolder, selectedVisuals, RecreateFixationsJson);

            if (results.All(r => r.Success))
            {
                var message = string.Join("\n", results.Where(r => r.Success && !string.IsNullOrEmpty(r.Message)).Select(r => r.Message));
                await displayAlertDialogService.DisplayAlertAsync("Success", $"Visualizations successfully created in folder {selectedFolder}\n\n{message}", "OK");
            }
            else
            {
                Console.WriteLine("Some visualizations failed:");
                var message = string.Join("\n", results.Where(r => !r.Success).Select(r => r.Message));
                await displayAlertDialogService.DisplayAlertAsync("Fail", $"Creation of some visualizations failed in folder {selectedFolder}\n\n{message}", "OK");
            }

        }


        private GazeFilterOptions GetGazeFilterOptions()
        {
            return localAppSettings.GetGazeFilterOptions();
        }

        [RelayCommand]
        private async Task SetGazeFilterOptions()
        {
            IsEnabledApplyFilter = false;
            await Task.Delay(300);
            localAppSettings.SetGazeFilterOptions(GazeFilterOptions);
            IsEnabledApplyFilter = true;
        }

    }
}
