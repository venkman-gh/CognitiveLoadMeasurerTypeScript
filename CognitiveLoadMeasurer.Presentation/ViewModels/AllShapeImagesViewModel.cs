using CognitiveLoadMeasurer.Domain.Helpers;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.Presentation.Views;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage.Facade;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace CognitiveLoadMeasurer.Presentation.ViewModels
{
    public partial class AllShapeImagesViewModel : BaseViewModel, IQueryAttributable
    {
        [ObservableProperty]
        private ImageSource uploadedSvgSource;

        [ObservableProperty]
        private bool isEditing;
        [ObservableProperty]
        private bool isEnabledPasteRawCode = true;
        [ObservableProperty]
        private bool isEnabledSave = true;
        [ObservableProperty]
        private string fileName;
        [ObservableProperty]
        private bool isVisible;
        [ObservableProperty]
        private bool isEnabled;
        //[ObservableProperty]
        //private bool isEnabledAddShapesToTask;
        [RelayCommand]
        private void ToggleEdit() => IsEditing = !IsEditing;


        private readonly IAllShapeImagesPageFacade allShapeImagesPageFacade;
        private readonly IFilePickerService filePickerService;
        private readonly IFolderPickerService folderPickerService;
        private readonly IDisplayAlertDialogService displayAlertDialogService;
        private readonly IActionSheetDialogService actionSheetDialogService;
        private List<Guid> selectedGuids;
        private List<ShapeImageDto> allShapeImageDtos { get; set; } = new List<ShapeImageDto>();
        public IList<object> SelectedShapeImageDtos { get; set; } = new ObservableCollection<object>(); //When binding SelectedItems in a CollectionView, the property is typically defined as an IList (or IList<object>) because the control doesn't support a strongly-typed collection for selections
        public ObservableCollection<ShapeImageDto> FilteredShapeImageDtos { get; set; } = new ObservableCollection<ShapeImageDto>();

        [ObservableProperty]
        private string filterText;



        [ObservableProperty]
        private bool isFileNameAscending = true;
        [ObservableProperty]
        private bool isRankingAscending = true;
        public string FileNameSortArrow => IsFileNameAscending ? "▲" : "▼";
        public string RankingSortArrow => IsRankingAscending ? "▲" : "▼";

        public AllShapeImagesViewModel
            (
            IAllShapeImagesPageFacade allShapeImagesPageFacade, 
            IFilePickerService filePickerService, 
            IFolderPickerService folderPickerService,
            IDisplayAlertDialogService displayAlertDialogService, 
            IActionSheetDialogService actionSheetDialogService,
            AppWindowService appWindowService
            ) : base(appWindowService)
        {
            this.allShapeImagesPageFacade=allShapeImagesPageFacade;
            this.filePickerService=filePickerService;
            this.folderPickerService=folderPickerService;
            this.displayAlertDialogService=displayAlertDialogService;
            this.actionSheetDialogService=actionSheetDialogService;
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("isEnabledAddShapesToTask", out var isVisible)) //When we navigate to this page from the startmenu, the researcher can only import shapes but not add it to a task, since this needs to be done from the TaskConfigurationPage
                if (bool.TryParse(isVisible as string, out bool boolIsVisible ))
                {
                    IsEnabledSave = boolIsVisible;
                    //isEnabledAddShapesToTask = boolIsVisible;
                }
        

            if (query.TryGetValue("selectedGuids", out var guidsParam)) //Contains the selected id's of the ShapeImages
            {
                if (guidsParam is string guidsString && !string.IsNullOrWhiteSpace(guidsString))
                {
                    selectedGuids = guidsString
                        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(Guid.Parse)
                        .ToList();
                }
            }

        }


    
        public async Task LoadDataAsync()
        {
            await LoadAllShapeImagesAsync();
            IsVisible = IsEnabled = allShapeImageDtos.Any();
            if (selectedGuids!=null && selectedGuids.Count>0)
            {
                await GetShapeImageDtosFromSelectedGuidsAsync();
            }
        }


        private async Task LoadAllShapeImagesAsync()
        {
            FilteredShapeImageDtos.Clear();
            var allSIDtos = await allShapeImagesPageFacade.GetShapeImageDtosAsync();
            if (!allSIDtos.Success)
            {
                await displayAlertDialogService.DisplayAlertAsync("Error", $"{allSIDtos.Message}");
            }
            else
            {
                allShapeImageDtos = allSIDtos.Data;
                var orderedShapeImages = allShapeImageDtos
                                .OrderBy(dto => dto.FileName)
                                .ToList();

                foreach (var img in orderedShapeImages)
                {
                    FilteredShapeImageDtos.Add(img);
                }
            }
        }



        partial void OnFilterTextChanged(string value)
        {
            ApplyFilter();
        }


        private void ApplyFilter()
        {
            IEnumerable<ShapeImageDto> filtered = allShapeImageDtos;

            // Filter by filename if FilterText is provided.
            if (!string.IsNullOrWhiteSpace(FilterText))
            {
                filtered = filtered.Where(img =>
                    img.FileName.IndexOf(FilterText, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            // Filter by MunznerRanking if a valid one is selected.
            //if (SelectedMunznerRanking != null && Enum.IsDefined(typeof(MunznerRanking), SelectedMunznerRanking.Value))
            //{
            //    filtered = filtered.Where(img => img.MunznerRanking == SelectedMunznerRanking.Value);
            //}

            // Update the filtered collection.
            FilteredShapeImageDtos.Clear();
            foreach (var img in filtered)
            {
                FilteredShapeImageDtos.Add(img);
            }
        }


        private async Task GetShapeImageDtosFromSelectedGuidsAsync()
        {
            //var selectedShapeImageDtos = await allShapeImagesPageFacade.GetSelectedShapeImageDtosAsync(selectedGuids);
            foreach (var id in selectedGuids)
            {
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    var shape = allShapeImageDtos.FirstOrDefault(s => s.ShapeImageDtoId == id);
                    if (shape != null)
                    {
                        SelectedShapeImageDtos.Add(shape);
                    }
                });
            }           
        }

        [RelayCommand]
        private async Task PasteRawSvgCodeAsync()
        {
            IsEnabledPasteRawCode = false;
            await Task.Delay(300);
            await Shell.Current.GoToAsync(nameof(EditShapeImagePage));
            IsEnabledPasteRawCode |= true;
        }


        [RelayCommand]
        private async Task UploadShapeImageAsync()
        {
            var allowedTypes = new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            { DevicePlatform.Android, new[] { "image/svg+xml" } },
            { DevicePlatform.iOS, new[] { "public.svg-image" } },
            { DevicePlatform.WinUI, new[] { ".svg" } },
            { DevicePlatform.MacCatalyst, new[] { "public.svg-image" } }
        };

            var filePickerResult = await filePickerService.PickMultipleFilesAsync("Select an SVG file", allowedTypes);
            if (filePickerResult == null)
            {
                await displayAlertDialogService.DisplayAlertAsync("Error", "No file was selected.", "OK");
                return;
            }
            foreach (var pickedFile in filePickerResult)
            {
                //var exportDir = allShapeImagesPageFacade.SetImagesFolderPath();
                var fileName = Path.GetFileNameWithoutExtension(pickedFile.FullPath);
                OperationResult fileExists = await allShapeImagesPageFacade.CheckIfShapeImageFileNameOccursInDbAsync(fileName);
                if (!fileExists.Success)
                {
                    await displayAlertDialogService.DisplayAlertAsync("Error", $"A shape with the name {fileName}  already exists in the database.", "OK");
                }
                else
                {
                    var shapeImage = await allShapeImagesPageFacade.SaveShapeImageAssetAsync(pickedFile.FullPath, pickedFile.FileName);
                }
            }

            //  UploadedSvgSource = ImageSource.FromFile(shapeImage.FilePath);
            await LoadDataAsync();
        }

        public async Task<OperationResult> UpdateShapeImageAsync(ShapeImageDto selectedDto)
        {
            return await allShapeImagesPageFacade.UpdateShapeImageAssetAsync(selectedDto);
        }

        [RelayCommand]
        private async Task DeleteShapeImageAsync(ShapeImageDto shapeImageDto)
        {
            bool areYouSure = await displayAlertDialogService.DisplayAlertAsync("Warning", "Are you sure? The image will be deleted.", "Yes", "Cancel");

            if (areYouSure && shapeImageDto.ShapeImageDtoId != Guid.Empty && !string.IsNullOrEmpty(shapeImageDto.FilePath))
            {
                var siExistsResult = await allShapeImagesPageFacade.CheckIfShapeImageIsUsedInTaskConfigurationAsync(shapeImageDto.ShapeImageDtoId);
                if (!siExistsResult.Success)
                {
                    await displayAlertDialogService.DisplayAlertAsync("Error", "The image is used in a task and cannot be deleted. Please remove the image from the task.", "OK");
                    return;
                }
                var delResult = await allShapeImagesPageFacade.DeleteShapeImageFromDiskAsync(shapeImageDto.FilePath);
                if (!delResult.Success)
                {
                    await displayAlertDialogService.DisplayAlertAsync("Error", "The image could not be deleted from disk.", "OK");
                }
                await allShapeImagesPageFacade.DeleteShapeImageAsync(shapeImageDto.ShapeImageDtoId);

                await LoadDataAsync();

            }
        }

        [RelayCommand]
        private async Task ExportShapeImageAsSvgToDiskAsync(ShapeImageDto shape)
        {
            var exportFolder = await folderPickerService.PickFolderAsync();
           await  allShapeImagesPageFacade.ExportShapeImageAsSvgToDiskAsync(shape.Data, exportFolder, shape.FileName);
        }

        [RelayCommand]
        private async Task SaveSelectedShapeImagesAsync()
        {
            IsEnabledSave = false;
            await Task.Delay(300);
            //bool haveMunsnerRankingFilledIn = allShapeImageDtos.All(img => img.MunznerRanking.HasValue);
            //if (!haveMunsnerRankingFilledIn)
            //{
            //    await displayAlertDialogService.DisplayAlertAsync("Error", "Please fill in all Munzner rankings before saving.", "OK");
            //    IsEnabledSave = true;
            //    return;
            //}
            bool containsItems = SelectedShapeImageDtos.Any();
            if(!containsItems)
            {
                await displayAlertDialogService.DisplayAlertAsync("Choose image", "Choose at least one image to save", "OK");
                IsEnabledSave = true;
                return;
            }
            IsEnabledSave = true;
            await NavigateBack();
        }

        [RelayCommand]
        private async Task EditShapeImageAsync(ShapeImageDto shape)
        {
            var route = $"{nameof(EditShapeImagePage)}?shapeImageId={shape.ShapeImageDtoId}";
            await Shell.Current.GoToAsync($"{route}");
        }


        public async Task NavigateBack()
        { //cast a list<object> to ShapeImageDto and then extracts the Guid which we send as a string back to the TaskConfigurationPage
            string guidParameter = string.Join(",",
                (SelectedShapeImageDtos?.Cast<ShapeImageDto>()
                    .Select(si => si.ShapeImageDtoId)
                 ?? Enumerable.Empty<Guid>()));

            var queryParams = new Dictionary<string, object>
            {
                { "selectedGuids", guidParameter }
            };

            await Shell.Current.GoToAsync("..", queryParams);
        }

        [RelayCommand]
        private void SortByFileName()
        {
            // Toggle ascending/descending if desired.
            // For example, using a bool property IsFileNameAscending.
            if (IsFileNameAscending)
            {
                var sorted = FilteredShapeImageDtos.OrderBy(img => img.FileName).ToList();
                IsFileNameAscending = false;
                UpdateFilteredCollection(sorted);
            }
            else
            {
                var sorted = FilteredShapeImageDtos.OrderByDescending(img => img.FileName).ToList();
                IsFileNameAscending = true;
                UpdateFilteredCollection(sorted);
            }
        }

        //[RelayCommand]
        //private void SortByMunznerRanking()
        //{
        //    if (IsRankingAscending)
        //    {
        //        var sorted = FilteredShapeImageDtos.OrderBy(img => img.MunznerRanking).ToList();
        //        IsRankingAscending = false;
        //        UpdateFilteredCollection(sorted);
        //    }
        //    else
        //    {
        //        var sorted = FilteredShapeImageDtos.OrderByDescending(img => img.MunznerRanking).ToList();
        //        IsRankingAscending = true;
        //        UpdateFilteredCollection(sorted);
        //    }
        //}

        private void UpdateFilteredCollection(IEnumerable<ShapeImageDto> sortedList)
        {
            FilteredShapeImageDtos.Clear();
            foreach (var img in sortedList)
            {
                FilteredShapeImageDtos.Add(img);
            }
        }

        partial void OnIsFileNameAscendingChanged(bool value)
        {
            OnPropertyChanged(nameof(FileNameSortArrow));
        }

        partial void OnIsRankingAscendingChanged(bool value)
        {
            OnPropertyChanged(nameof(RankingSortArrow));
        }
    }
}
