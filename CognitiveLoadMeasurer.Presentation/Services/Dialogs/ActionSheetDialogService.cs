using CognitiveLoadMeasurer.UseCases.Services.Interfaces;

namespace CognitiveLoadMeasurer.Presentation.Services.Dialogs
{
    public class ActionSheetDialogService : IActionSheetDialogService
    {
        public async Task<string> DisplayActionSheetAsync(string title, string cancel, string destroy, params string[] buttons)
        {
            return await Shell.Current.DisplayActionSheet(title, cancel, destroy, buttons);
        }


        public async Task<DialogValues> DisplayCustomActionSheetAsync(string[] buttons)
        {
            string title = "Choose an action";
            string cancel = "Cancel";
            string destroy = null;

            string userChoice = await DisplayActionSheetAsync(title, cancel, destroy, buttons);

            switch (userChoice)
            {
                case nameof(DialogValues.Delete):
                    return DialogValues.Delete;
                case nameof(DialogValues.Overwrite):
                    return DialogValues.Overwrite;
                case nameof(DialogValues.Open):
                    return DialogValues.Open;
                case nameof(DialogValues.Use):
                    return DialogValues.Use;
                case nameof(DialogValues.Keep):
                    return DialogValues.Keep;
                case null:
                    return DialogValues.Cancel;
                default:
                    return DialogValues.Cancel;
            }
        }

    }

}
