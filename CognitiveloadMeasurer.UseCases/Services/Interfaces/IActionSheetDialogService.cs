namespace CognitiveLoadMeasurer.UseCases.Services.Interfaces
{
    public interface IActionSheetDialogService
    {
        Task<string> DisplayActionSheetAsync(string title, string cancel, string destroy, params string[] buttons);
    }
}