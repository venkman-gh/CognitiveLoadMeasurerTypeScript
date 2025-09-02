namespace CognitiveLoadMeasurer.UseCases.Services.Interfaces
{
    public interface IDisplayAlertDialogService
    {
        public Task DisplayAlertAsync(string title, string message, string buttonTitle);
        public Task<bool> DisplayAlertAsync(string title, string message, string acceptButtonTitle = "OK", string cancelButtonTitle = "Delete");
    }

}