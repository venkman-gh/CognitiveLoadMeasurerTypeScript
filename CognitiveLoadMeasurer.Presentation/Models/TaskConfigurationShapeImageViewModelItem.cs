using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CognitiveLoadMeasurer.Presentation.Models
{
    public partial class TaskConfigurationShapeImageViewModelItem : ObservableObject
    {
        public TaskConfigurationShapeImageDto TaskConfigurationShapeImageDto { get; }

        public TaskConfigurationShapeImageViewModelItem(TaskConfigurationShapeImageDto dto)
        {
            TaskConfigurationShapeImageDto = dto;
            UseOrbit = dto.UseOrbit;
            UseRotation = !dto.UseOrbit;
        }

        [ObservableProperty]
        private bool useOrbit;

        [ObservableProperty]
        private bool useRotation = true;

        partial void OnUseOrbitChanged(bool value)
        {
            if (value)
            {
                UseRotation = false;
                TaskConfigurationShapeImageDto.UseOrbit = true;
            }
        }

        partial void OnUseRotationChanged(bool value)
        {
            if (value)
            {
                UseOrbit = false;
                TaskConfigurationShapeImageDto.UseOrbit = false;
            }
        }

        public double RotationSpeed
        {
            get => TaskConfigurationShapeImageDto.RotationSpeed;
            set
            {
                if (TaskConfigurationShapeImageDto.RotationSpeed != value)
                {
                    TaskConfigurationShapeImageDto.RotationSpeed = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool RotateClockwise
        {
            get => TaskConfigurationShapeImageDto.RotateClockwise;
            set
            {
                if (TaskConfigurationShapeImageDto.RotateClockwise != value)
                {
                    TaskConfigurationShapeImageDto.RotateClockwise = value;
                    OnPropertyChanged();
                }
            }
        }
    }

}
