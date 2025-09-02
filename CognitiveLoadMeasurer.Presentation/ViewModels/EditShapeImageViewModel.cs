using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Services;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.EditShapeImagePage.Facade;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Text;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{
    public partial class EditShapeImageViewModel : BaseViewModel, IQueryAttributable
    {
        private Guid shapeImageId;
        [ObservableProperty]
        private string svgCode;
        [ObservableProperty]
        private string fileName;
        [ObservableProperty]
        private bool isEnabledCopyCode = true;

        [ObservableProperty]
        private bool isEnabledSave = true;
        [ObservableProperty]
        private ImageSource previewImage;
        private readonly IEditShapeImagePageFacade editShapeImagePageFacade;
        private readonly IDisplayAlertDialogService dialogService;
        private readonly IInvalidateCacheHelper invalidateCacheHelper;
        [ObservableProperty]
        private ShapeImageDto shapeImageDto;

        public EditShapeImageViewModel
        (
            IEditShapeImagePageFacade editShapeImagePageFacade,
            IDisplayAlertDialogService dialogService,
            AppWindowService appWindowService,
            IInvalidateCacheHelper invalidateCacheHelper
        ) :  base(appWindowService)
        {
            this.editShapeImagePageFacade=editShapeImagePageFacade;
            this.dialogService=dialogService;
            this.invalidateCacheHelper=invalidateCacheHelper;
            shapeImageId = Guid.Empty;
            SvgCode = string.Empty;
            FileName = string.Empty;
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("shapeImageId", out var idObj) && Guid.TryParse(idObj.ToString(), out Guid shapeImageId))
            {
                this.shapeImageId = shapeImageId;
            }
        }


        public async Task LoadDataAsync()
        {
            if (shapeImageId != Guid.Empty)
            {
                await GetShapeImageDtoAsync();
            }
        }

        private async Task GetShapeImageDtoAsync()
        {
            var siDto = await editShapeImagePageFacade.GetShapeImageDtoAsync(shapeImageId);
            if (!siDto.Success)
            {
                await dialogService.DisplayAlertAsync("Error", "No images found!");
            }
            else
            {
                ShapeImageDto = siDto.Data;
                FileName = ShapeImageDto.FileName;
                if (ShapeImageDto?.Data != null)
                {
                    SvgCode = Encoding.UTF8.GetString(ShapeImageDto.Data);
                }
            }
        }

        [RelayCommand]
        private async Task CopySvgCodeAsync()
        {
            IsEnabledCopyCode = false;
            await Task.Delay(300);
            if (!string.IsNullOrWhiteSpace(SvgCode))
            {
                await Clipboard.SetTextAsync(SvgCode);
            }
            IsEnabledCopyCode |= true;
        }



        [RelayCommand]
        private async Task SaveAsync()
        { 
            IsEnabledSave = false;
            await Task.Delay(300);

            if (!SvgValidator.IsSvgValid(SvgCode))
            {
                dialogService.DisplayAlertAsync("Warning", "The svg code could not be parsed. Please check the syntax.", "Ok");
                IsEnabledSave = true;
                return;
            }


            if (!StringValidator.IsValidString(FileName))
            {
                await dialogService.DisplayAlertAsync("Warning", "Enter a valid filename.", "OK");
                IsEnabledSave = true;
                return;
            }

            if (shapeImageId == Guid.Empty) // This is a new svg
            {
                var fileNameUnique = await editShapeImagePageFacade.CheckIfShapeImageFileNameOccursInDbAsync(FileName);
                if (!fileNameUnique.Success)
                {
                    await dialogService.DisplayAlertAsync("Warning", $"Filename {FileName} already occurs in the db.", "OK");
                    IsEnabledSave = true;
                    return;
                }

                shapeImageId = Guid.NewGuid();
                byte[] svgBytes = Encoding.UTF8.GetBytes(SvgCode);
                var shapeImage = await editShapeImagePageFacade.SaveShapeImageAsync(shapeImageId, FileName, svgBytes);
                if (!shapeImage.Success)
                {
                    await dialogService.DisplayAlertAsync("Warning", "Saving the svg code failed. Please check your syntax.", "OK");
                    IsEnabledSave = true;
                    return;
                }
                IsEnabledSave = true;
            }
            else
            {
                var result = await editShapeImagePageFacade.UpdateShapeImageDtoAsync(ShapeImageDto, svgCode, FileName);
                if (!result.Success)
                {
                    await dialogService.DisplayAlertAsync("Warning", "Saving the svg code failed.", "OK");
                    IsEnabledSave = true;
                    return;
                }
            }
            await invalidateCacheHelper.InvalidateCacheByShapeImageIdAsync(shapeImageId);
            await NavigateBackASync();
        }

        private async Task NavigateBackASync()
        {
            await Shell.Current.GoToAsync("..");
        }

       
    }
}