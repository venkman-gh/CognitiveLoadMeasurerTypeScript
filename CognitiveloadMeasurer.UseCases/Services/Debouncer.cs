namespace CognitiveLoadMeasurer.UseCases.Services
{
    /// <summary>
    /// Used to delay db operations for a timespan, e..g. in situations where users need to select multiple checkboxes and store the selection in the db, a handler like OnCheckboxChecked could flood the db.
    /// </summary>
    public class Debouncer
    {
        private CancellationTokenSource _cancellationTokenSource;

        public async Task DebounceAsync(Func<Task> action, int delayMilliseconds)
        {
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource = new CancellationTokenSource();

            try
            {
                await Task.Delay(delayMilliseconds, _cancellationTokenSource.Token);
                await action();
            }
            catch (TaskCanceledException)
            {
                // Ignore cancellation
            }
        }
    }

}
