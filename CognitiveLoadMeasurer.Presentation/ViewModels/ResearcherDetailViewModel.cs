using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{
    //    [QueryProperty(nameof(ProjectTitle), "projectTitle")] //Vervangen door IQueryAttributable
    public partial class ResearcherDetailViewModel : BaseViewModel, IQueryAttributable
    {
        [ObservableProperty]
        private ResearcherDto researcherDto;

        [ObservableProperty]
        private string researcherId;

        [ObservableProperty]
        private bool isEnabled = true;

        private readonly IResearcherRepository researcherService;
        private readonly IResearcherDtoFactory researcherDtoFactory;
        private readonly IDisplayAlertDialogService displayAlertDialogService;

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("researcherId", out var id))
            {
                ResearcherId = id as string;
                Debug.WriteLine($"researcherId set via ApplyQueryAttributes: {ResearcherId}");
            }
        }



        public ResearcherDetailViewModel(
            IResearcherRepository researcherService, 
            IResearcherDtoFactory researcherDtoFactory,
            IDisplayAlertDialogService displayAlertDialogService,
            AppWindowService appWindowService
            ) : base(appWindowService)
        {
            this.researcherService=researcherService;
            this.researcherDtoFactory=researcherDtoFactory;
            this.displayAlertDialogService=displayAlertDialogService;
        }

        public async Task GetResearcher()
        {
            if (!string.IsNullOrEmpty(ResearcherId))
            {
                Guid id = Guid.Parse(ResearcherId);
                var researcher = await researcherService.GetByIdAsync(id);

                if (!researcher.Success)
                {
                    await displayAlertDialogService.DisplayAlertAsync("Error", "Failed to retrieve researcher from db!", "OK");
                } else
                {
                    ResearcherDto = this.researcherDtoFactory.Create(researcher.Data.Id, researcher.Data.FirstName, researcher.Data.LastName);
                }
             
            }
        }



        //[RelayCommand]
        //public async Task SaveNewResearcher()
        [RelayCommand]
        public async Task UpdateResearcherAsync()
        {
            isEnabled = false;
            await Task.Delay(300);
            if (ResearcherDto  != null)
            {
              await this.researcherService.UpdateAsync(ResearcherDto);
            }
            isEnabled = true;
            await NavigateBack();
        }

        private async Task NavigateBack()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
