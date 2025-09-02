using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;

public partial class SelectableMunznerRanking : ObservableObject
{
    private readonly IDisplayAlertDialogService _alertService;

    public SelectableMunznerRanking(IDisplayAlertDialogService alertService)
    {
        _alertService = alertService;
    }

    private MunznerRankingMetadata _lastValid;

    [ObservableProperty]
    private MunznerRankingMetadata selected;

    private bool _isInitialized = false;

    partial void OnSelectedChanged(MunznerRankingMetadata value)
    {
        if (!_isInitialized)
        {
            _lastValid = value;
            _isInitialized = true;
            return;
        }

        if (value?.Value == (MunznerRanking)(-1))
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                Selected = _lastValid;
                await _alertService.DisplayAlertAsync("Invalid selection!", "Please pick a Munzner Ranking.", "OK");
            });
        }
        else
        {
            _lastValid = value;
        }
    }

}
