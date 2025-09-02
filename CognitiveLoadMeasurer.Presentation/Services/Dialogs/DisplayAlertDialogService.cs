using CognitiveLoadMeasurer.UseCases.Services.Interfaces;

namespace CognitiveLoadMeasurer.Presentation.Services.Dialogs
{
    public class DisplayAlertDialogService : IDisplayAlertDialogService
    {
        public async Task DisplayAlertAsync(string title, string message, string buttonTitle)
        {
            //return await Application.Current.MainPage.DisplayActionSheet(title, cancel, destruction, buttons);
            Shell.Current.DisplayAlert(title, message, buttonTitle);
        }

        public async Task<bool> DisplayAlertAsync(string title, string message, string acceptButtonTitle = "OK", string cancelButtonTitle = "Delete")
        {
            return await Shell.Current.DisplayAlert(title, message, acceptButtonTitle, cancelButtonTitle);
        }

    }

}
