namespace CognitiveLoadMeasurer.UseCases.Services.Interfaces
{ 
    public interface IPromptDialogService
    {
        public Task<string> DisplayPromptAsync(string title, string message, string buttonTitle, string initialValue);

    }
}