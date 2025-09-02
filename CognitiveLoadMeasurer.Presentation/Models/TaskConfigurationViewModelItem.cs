using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace CognitiveLoadMeasurer.Presentation.Models
{
    public partial class TaskConfigurationViewModelItem : ObservableObject
    {
        public TaskConfigurationDto TaskConfigurationDto { get; }

        [ObservableProperty]
        private bool isMoveUpEnabled;

        [ObservableProperty]
        private bool isMoveDownEnabled;
        [ObservableProperty]
        private string nr;
        private readonly Func<TaskConfigurationViewModelItem, Task> _onDuplicateAsync;


        private readonly ObservableCollection<TaskConfigurationViewModelItem> _parentCollection;

        public TaskConfigurationViewModelItem(
             TaskConfigurationDto dto,
             ObservableCollection<TaskConfigurationViewModelItem> parentCollection,
             Func<TaskConfigurationViewModelItem, Task> onDuplicateAsync)
        {
            TaskConfigurationDto = dto;
            _parentCollection = parentCollection;
            _onDuplicateAsync = onDuplicateAsync;
        }


        [RelayCommand]
        private void MoveUp()
        {
            int currentIndex = _parentCollection.IndexOf(this);
            if (currentIndex > 0)
            {
                _parentCollection.Move(currentIndex, currentIndex - 1);
            }
        }

        [RelayCommand]
        private void MoveDown()
        {
            int currentIndex = _parentCollection.IndexOf(this);
            if (currentIndex < _parentCollection.Count - 1)
            {
                _parentCollection.Move(currentIndex, currentIndex + 1);
            }
        }

        [RelayCommand]
        private async Task DuplicateAsync()
        {
            if (_onDuplicateAsync is not null)
                await _onDuplicateAsync(this);
        }


    }
}