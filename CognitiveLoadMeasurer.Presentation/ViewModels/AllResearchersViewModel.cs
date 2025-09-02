using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Services;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.Presentation.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.Presentation.Services;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{
    public partial class AllResearchersViewModel: BaseViewModel
    {
        public ObservableCollection<ResearcherDto> Researchers { get; set; } = new ObservableCollection<ResearcherDto>();
        [ObservableProperty]
        private ResearcherDto researcherDto;

        [ObservableProperty]
        public string message;
        [ObservableProperty]
        public bool isEnabled = true; 
        [ObservableProperty]
        public bool isVisible;
        [ObservableProperty]
        private bool isVisible2;
        private readonly IResearcherRepository researcherService;
        private readonly IResearcherDtoFactory researcherDtoFactory;
        private readonly IActionSheetDialogService actionSheetDialogService;
        private readonly IDisplayAlertDialogService displayAlertDialogService;
        private readonly IDataTransferService dataTransferService;
        private readonly IFileDirectoryManager fileDirectoryManager;
        private readonly ILocalAppSettings appFolderService;

        public AllResearchersViewModel(
            IResearcherRepository researcherService, 
            IResearcherDtoFactory researcherDtoFactory, 
            IActionSheetDialogService actionSheetDialogService, 
            IDisplayAlertDialogService displayAlertDialogService, 
            IDataTransferService dataTransferService,
            IFileDirectoryManager fileDirectoryManager,
            ILocalAppSettings appFolderService,
            AppWindowService appWindowService 
            ) : base(appWindowService)
        {
            this.researcherService=researcherService;
            this.researcherDtoFactory=researcherDtoFactory;
            this.actionSheetDialogService=actionSheetDialogService;
            this.displayAlertDialogService=displayAlertDialogService;
            this.dataTransferService=dataTransferService;
            this.fileDirectoryManager=fileDirectoryManager;
            this.appFolderService=appFolderService;
            //IsVisible = true;
        }

        public async Task LoadDataAsync()
        {
            ResearcherDto = researcherDtoFactory.Create(Guid.Empty, string.Empty, string.Empty);
            await GetAllResearchersAsync();
        }

        public async Task GetAllResearchersAsync()
        {
            Researchers.Clear();
            var researchers = await researcherService.GetAllAsync();
            if (!researchers.Success)
                await displayAlertDialogService.DisplayAlertAsync("Error", $"Failed to retrieve researchers from te db: {researchers.Message}");
            if (researchers.Data.Any())
            {
                var sortedResearchers = researchers.Data.OrderBy(r => r.FirstName).ToList();
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    foreach (var r in sortedResearchers)
                    {
                        var rDto = researcherDtoFactory.Create(r.Id, r.FirstName, r.LastName);
                        Researchers.Add(rDto);
                    }
                });
            } else
            {
                IsVisible = false;
            }
        }

        [RelayCommand]
        public async Task SaveNewResearcher()
        {
            IsEnabled = false;
            await Task.Delay(200);
           // await GetAllResearchers(); // Dit is nodig omdat als je FirstName of LastName entry wijzigt dan verandert dit automatisch mee in de ObservableCollection
            var existingResearchers = await researcherService.GetAllAsync();
            if (!StringValidator.IsValidString(ResearcherDto.FirstName) || !StringValidator.IsValidString(ResearcherDto.LastName))
            {
                IsVisible = true;
                Message = "Please enter a valid surname and lastname.";
            }
            else if (existingResearchers.Data.Any(r => r.FirstName == ResearcherDto.FirstName && r.LastName == ResearcherDto.LastName))
            {
                IsVisible = true;
                Message = "Researcher already exists. Enter a unique name.";
            }
            else
            {
                IsVisible = false;
                dataTransferService.DirResearcher = ResearcherDto.FullName;
                fileDirectoryManager.EnsureDirectoryCreated(Path.Combine(appFolderService.GetOutputFolder(), ResearcherDto.FullName));
                // Check if the researcher already exists in the context
                if (existingResearchers.Data.Any(r => r.Id == ResearcherDto.ResearcherDtoId))
                {
                    // Update the existing researcher instead of creating a new one
                    await researcherService.UpdateAsync(ResearcherDto);
                }
                else
                {
                    // Only save if the researcher is new
                    var result = await researcherService.SaveAsync(ResearcherDto);
                }
               // ResearcherDto.ResearcherDtoId = Guid.Empty;
               // ResearcherDto.FirstName = string.Empty;
               // researcherDto.LastName = string.Empty;
                await LoadDataAsync();
            }
            IsEnabled = true;
        }


        [RelayCommand]
        public async Task GoToResearcherAsync(ResearcherDto r)
        {
            if (r != null)
            {
                var rDto = await researcherService.GetByIdAsync(r.ResearcherDtoId);
                var route = $"{nameof(ResearcherDetailPage)}?researcherId={rDto.Data.Id.ToString()}";
                await Shell.Current.GoToAsync(route);
            }
        }


        public async Task HandleItemSelectionAsync(ResearcherDto res)
        {
            string[] buttons = { "Show or create experiments","Delete"};
            string title = "Choose an action";
            string cancel = "Cancel";
            string destroy = null; // No destructive action in this case

            string userChoice = await actionSheetDialogService.DisplayActionSheetAsync(title, cancel, destroy, buttons);

            switch (userChoice)
            {
                case "Delete":
                    bool areYouSure = await displayAlertDialogService.DisplayAlertAsync("Warning", "Are you sure? The researcher and related experiments will be deleted. The tasks on the related experiments will not be deleted", "Yes", "Cancel");
                    if (areYouSure && res.ResearcherDtoId != Guid.Empty && ! string.IsNullOrEmpty(res.FirstName) && ! string.IsNullOrEmpty(res.LastName))
                    {
                        await researcherService.DeleteAsync(res.ResearcherDtoId);
                        await fileDirectoryManager.DeleteFolderAsync(Path.Combine(appFolderService.GetOutputFolder(), res.FullName));
                        Researchers.Remove(ResearcherDto);
                        await LoadDataAsync();

                    }
                    break;
                case "Show or create experiments":
                    await GoToAllExperimentsAsync(res);
                    break;
               // case "Edit":
               // To do: make sure the new name is reflected in the folder and all referenced attributes
               //     await GoToResearcherAsync(res);
                //    break;
                default:
                    // Handle cancel action
                    break;
            }
        }


        public async Task GoToAllExperimentsAsync(ResearcherDto r)
        {
            if (r != null)
            {
                var rDto = await researcherService.GetByIdAsync(r.ResearcherDtoId);
                var route = $"{nameof(AllExperimentsPage)}?researcherId={r.ResearcherDtoId}";
                await Shell.Current.GoToAsync(route);
            }
            
        }
    }
}
