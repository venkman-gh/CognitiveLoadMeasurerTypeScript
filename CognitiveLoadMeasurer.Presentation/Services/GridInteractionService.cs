using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveLoadMeasurer.Presentation.Services
{
    public class GridInteractionService : IGridInteractionService
    {
        public async Task HandleCellTap(TaskConfigurationShapeImageDto TaskConfigurationShapeImageDto, Func<TaskConfigurationShapeImageDto, Task> onTapped)
        {
            if (onTapped != null)
            {
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await onTapped(TaskConfigurationShapeImageDto);
                });
            }
        }
    }
}

