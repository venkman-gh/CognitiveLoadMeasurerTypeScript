using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace CognitiveLoadMeasurer.Presentation.Mappers
{
    public static class MunznerRankingMapper
    {
        //This mapper is a workaround that delays the picker assignment because if the UI is still rendering when we do this assignment, the assignment fails because the picker is not ready
        //When the CollectionView renders, it builds SelectableMunznerRanking objects and binds their Selected to the Picker.SelectedItem
        //At this point, the UI does not yet know what item is selected
        //So MAUI's binding engine actively sets Selected = null
        //That overwrites your correct assignment

        public static List<SelectableMunznerRanking> ToSelectableWithDelayedSelection(
            List<MunznerRanking> selectedEnums,
            ObservableCollection<MunznerRankingMetadata> availableMetadata,
            IDisplayAlertDialogService alertService)
        {
            var metadataByEnum = availableMetadata.ToDictionary(m => m.Value);
            var result = new List<SelectableMunznerRanking>();

            foreach (var enumValue in selectedEnums)
            {
                var wrapper = new SelectableMunznerRanking(alertService)
                {
                    Selected = null // initially set to null
                };

                result.Add(wrapper);

                // Delay assignment to ensure the Picker binding is finished
                Dispatcher.GetForCurrentThread()?.StartTimer(TimeSpan.FromMilliseconds(250), () =>
                {
                    if (metadataByEnum.TryGetValue(enumValue, out var meta))
                    {
                        wrapper.Selected = meta;
                        Debug.WriteLine($"✅ DELAYED → Set Selected: {meta.DisplayName}");
                    }
                    return false;

                });


            }

            return result;
        }
    }
}
