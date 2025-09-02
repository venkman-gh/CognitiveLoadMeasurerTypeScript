using CognitiveLoadMeasurer.UseCases.Services.Interfaces;

namespace CognitiveLoadMeasurer.Presentation.Services.Dialogs
{
    public class PromptDialogService : IPromptDialogService
    {

        public async Task<string> DisplayPromptAsync(string title, string message, string buttonTitle, string initialValue)
        {
            return await Shell.Current.DisplayPromptAsync(title, message, buttonTitle, initialValue: initialValue);
        }


    }
}
