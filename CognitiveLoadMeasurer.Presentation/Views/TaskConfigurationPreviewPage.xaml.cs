using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.Presentation.ViewModels;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using System.Diagnostics;

namespace CognitiveLoadMeasurer.Presentation.Views
{
    public partial class TaskConfigurationPreviewPage : ContentPage
    {
        public TaskConfigurationPreviewViewModel ViewModel { get; set; }

        private readonly IAnimationService animationService;

        public TaskConfigurationPreviewPage
            (
            TaskConfigurationPreviewViewModel viewModel,
            IAnimationService animationService
            )
        {
            InitializeComponent();
            ViewModel = viewModel;
            this.animationService=animationService;
            BindingContext = ViewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (ViewModel.CachedGrid != null)
            {
                ImagesGrid.Children.Clear();
                ImagesGrid.Children.Add(ViewModel.CachedGrid);
                StartAnimations(); //  Start animations only when the page is shown
                ViewModel.EnterFullScreen();
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            animationService.StopAllAnimations();
            ViewModel.ExitFullScreen();
        }

        public void StartAnimations()
        {
            if (ViewModel.CachedGrid == null) return;

            foreach (var child in ViewModel.CachedGrid.Children)
            {
                if (child is Border border && border.Content is Image image
                    && image.BindingContext is TaskConfigurationShapeImageDto taskConfigShapeImageDto)
                {
                    if (taskConfigShapeImageDto.RotationSpeed > 0 && ViewModel.TaskConfigurationDto.EnableAnimation)
                    {
                        int row = Grid.GetRow(border);
                        int col = Grid.GetColumn(border);

                        if (taskConfigShapeImageDto.UseOrbit)
                        {
                            animationService.StartOrbitAnimation(image, taskConfigShapeImageDto.RotationSpeed,
                                taskConfigShapeImageDto.RotateClockwise, rowHeight: 100, col, row);
                        }
                        else
                        {
                            animationService.StartRotationAnimation(image, taskConfigShapeImageDto.RotationSpeed,
                                taskConfigShapeImageDto.RotateClockwise);
                        }
                    }
                }
            }
        }


        public async Task PreloadGridAsync(double appHeight)
        {
            await ViewModel.PreloadGridAsync(appHeight);
        }





    }
}
