using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using System.Collections.Concurrent;

namespace CognitiveLoadMeasurer.Presentation.Services
{
    public class GridFactory : IGridFactory
    {
        private static readonly Dictionary<string, ImageSource> _imageCache = new();
        private readonly ConcurrentDictionary<Image, CancellationTokenSource> _runningAnimations = new();

        public Grid CreateGrid(TaskConfigurationDto taskConfigDto, double appHeight, bool showSolution, bool drawBorder, Func<TaskConfigurationShapeImageDto, Task> onCellTapped)
        {
            var grid = new Grid();
            var gridList = GenerateGridList(taskConfigDto);
            int rows = taskConfigDto.Rows;
            int columns = taskConfigDto.Columns;

            double availableHeight = appHeight > 0 ? appHeight : 600;
            double spacerHeight = 20;
            double contentHeight = availableHeight - spacerHeight;
            double rowHeight = contentHeight / rows;

            grid.HeightRequest = availableHeight;

            for (int r = 0; r < rows; r++)
                grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(rowHeight, GridUnitType.Absolute) });

            for (int c = 0; c < columns; c++)
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(rowHeight, GridUnitType.Absolute) });

            int index = 0;
            foreach (var taskConfigShapeImageDto in gridList)
            {
                int row = index / columns;
                int col = index % columns;
                index++;

                // ✅ Ensure valid TaskConfigurationShapeImageDto
                if (taskConfigShapeImageDto != null)
                {
                    var cellContent = CreateGridCell(taskConfigShapeImageDto, rowHeight, taskConfigDto.SolutionShapeImageDtoId, showSolution, drawBorder, row, col, onCellTapped);
                    Grid.SetRow(cellContent, row);
                    Grid.SetColumn(cellContent, col);
                    grid.Children.Add(cellContent);
                }
            }

            return grid;
        }

        private View CreateGridCell(TaskConfigurationShapeImageDto taskConfigShapeImageDto, double rowHeight, Guid solutionId, bool showSolution, bool drawBorder, int row, int col, Func<TaskConfigurationShapeImageDto, Task> onCellTapped)
        {
            var shapeImageDto = taskConfigShapeImageDto?.ShapeImageDto;
            if (shapeImageDto == null) return new BoxView { Color = Colors.Gray, HeightRequest = rowHeight, WidthRequest = rowHeight };

            ImageSource imgSource = GetCachedImageSource(shapeImageDto);

            var image = new Image
            {
                Source = imgSource,
                HeightRequest = rowHeight,
                WidthRequest = rowHeight,
                Aspect = Aspect.AspectFit,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                BindingContext = taskConfigShapeImageDto 
            };

            var border = new Border
            {
                Stroke = shapeImageDto.ShapeImageDtoId == solutionId && showSolution ? Colors.Red : Colors.Black,
                StrokeThickness = drawBorder ? 1 : 0,
                Margin = new Thickness(0, 0, 1, 1),
                HeightRequest = rowHeight,
                WidthRequest = rowHeight,
                Content = image
            };

            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += async (s, e) =>
            {
                if (border.Content is Image tappedImage && tappedImage.BindingContext is TaskConfigurationShapeImageDto tappedTaskConfigShape)
                {
                    // Animate scaling: scale up to 1.2x and back to 1.0x
                    await border.ScaleTo(1.2, 300, Easing.CubicInOut);
                    await border.ScaleTo(1.0, 300, Easing.CubicInOut);

                    onCellTapped?.Invoke(tappedTaskConfigShape); // Call ViewModel method
                }
            };
            border.GestureRecognizers.Add(tapGesture);

            return border;
        }

        /// <summary>
        /// Generates a structured grid list of TaskConfigurationShapeImageDto objects.
        /// </summary>
        private List<TaskConfigurationShapeImageDto> GenerateGridList(TaskConfigurationDto taskConfigDto)
        {
            int rows = taskConfigDto.Rows;
            int columns = taskConfigDto.Columns;
            List<TaskConfigurationShapeImageDto> gridList = new();

            var candidateImages = taskConfigDto.TaskConfigurationShapeImageDtos?.ToList() ?? new List<TaskConfigurationShapeImageDto>();

            var solutionImage = candidateImages.FirstOrDefault(img => img.ShapeImageDto.ShapeImageDtoId == taskConfigDto.SolutionShapeImageDtoId)
                ?? new TaskConfigurationShapeImageDto { ShapeImageDto = taskConfigDto.SolutionShapeImageDto };

            if (solutionImage != null && candidateImages.Count > 1)
            {
                candidateImages.RemoveAll(img => img.ShapeImageDto.ShapeImageDtoId == solutionImage.ShapeImageDto.ShapeImageDtoId);
            }

            int totalCells = rows * columns;
            var rnd = new Random();

            for (int i = 0; i < totalCells - 1; i++)
            {
                if (candidateImages.Count == 0) break;
                int index = rnd.Next(candidateImages.Count);
                gridList.Add(candidateImages[index]);
            }

            int solutionPosition = taskConfigDto.SolutionRow * columns + taskConfigDto.SolutionColumn;
            if (solutionPosition < gridList.Count)
                gridList.Insert(solutionPosition, solutionImage);
            else
                gridList.Add(solutionImage);

            while (gridList.Count < totalCells)
            {
                int index = rnd.Next(candidateImages.Count);
                gridList.Add(candidateImages[index]);
            }

            return gridList;
        }

        private ImageSource GetCachedImageSource(ShapeImageDto imageDto)
        {
            if (imageDto == null)
                return null;

            string key = imageDto.ShapeImageDtoId.ToString();

            if (_imageCache.TryGetValue(key, out var imageSource))
            {
                return imageSource;
            }
            else
            {
                imageSource = SvgImageHelper.ConvertSvgBytesToImageSource(imageDto.Data);
                _imageCache[key] = imageSource;
                return imageSource;
            }
        }


        public static void ClearImageCache(Guid shapeImageDtoId)
        {
            string key = shapeImageDtoId.ToString();
            if (_imageCache.ContainsKey(key))
            {
                _imageCache.Remove(key);
            }
        }

    }
}
