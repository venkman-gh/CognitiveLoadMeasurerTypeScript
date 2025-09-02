using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces
{
    public interface IGenerateGridListWithShapeImageDtosUseCase
    {
        List<ShapeImageDto> Execute(TaskConfigurationDto taskConfigurationDto);
    }
}