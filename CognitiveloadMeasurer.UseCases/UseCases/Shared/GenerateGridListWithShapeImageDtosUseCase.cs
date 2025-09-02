//using CognitiveLoadMeasurer.UseCases.Models.Dtos;
//using CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces;
//using CognitiveLoadMeasurer.UseCases.Models.Dtos;

//namespace CognitiveLoadMeasurer.UseCases.UseCases.Shared
//{
//    public class GenerateGridListWithShapeImageDtosUseCase: IGenerateGridListWithShapeImageDtosUseCase
//    {

//        public List<ShapeImageDto> Execute(TaskConfigurationDto taskConfigurationDto)
//        {
//            int rows;
//            int columns;
//            List<ShapeImageDto> gridList = new();
//            if (taskConfigurationDto != null)
//            {
//                rows = taskConfigurationDto.Rows;
//                columns = taskConfigurationDto.Columns;

//                // Retrieve the solution image DTO.
//                var selectedSolutionShapeImageDto = taskConfigurationDto.SolutionShapeImageDto;

//                // Get the candidate shape images from the TaskConfigurationShapeImageDtos.
//                var candidateImages = taskConfigurationDto.TaskConfigurationShapeImageDtos?
//                    .Select(tcs => tcs.ShapeImageDto)
//                    //.DistinctBy(dto => dto.ShapeImageDtoId) // Ensure uniqueness
//                    .ToList() ?? new List<ShapeImageDto>();

//                // Ensure the solution image is included once.
//                var solutionImage = candidateImages.FirstOrDefault(img => img.ShapeImageDtoId == taskConfigurationDto.SolutionShapeImageDtoId);
//                if (solutionImage == null && taskConfigurationDto.SolutionShapeImageDto != null)
//                {
//                    candidateImages.Add(taskConfigurationDto.SolutionShapeImageDto);
//                    solutionImage = taskConfigurationDto.SolutionShapeImageDto;
//                }
//                else if (solutionImage != null)
//                {                     // Remove duplicates if present.
//                    if (candidateImages.Count > 1)
//                    {
//                        candidateImages.RemoveAll(img => img.ShapeImageDtoId == taskConfigurationDto.SolutionShapeImageDtoId);
//                    }
//                }

//                int totalCells = rows * columns;
//                var rnd = new Random();
//                // Fill totalCells-1 cells randomly with candidate images (which are not the solution).
//                for (int i = 0; i < totalCells - 1; i++)
//                {
//                    if (candidateImages.Count == 0)
//                        break;
//                    int index = rnd.Next(candidateImages.Count);
//                    gridList.Add(candidateImages[index]);
//                }

//                // Insert the solution image at a predefined position.
//                int solutionPosition = taskConfigurationDto.SolutionRow * columns + taskConfigurationDto.SolutionColumn;
//                gridList.Insert(solutionPosition, solutionImage);

//                // If for any reason gridList has fewer than totalCells (due to insufficient candidates),
//                // you might choose to reuse random candidates to fill the grid.
//                while (gridList.Count < totalCells)
//                {
//                    int index = rnd.Next(candidateImages.Count);
//                    gridList.Add(candidateImages[index]);
//                }
//            }
//            return gridList;

//        }

//    }
//}
