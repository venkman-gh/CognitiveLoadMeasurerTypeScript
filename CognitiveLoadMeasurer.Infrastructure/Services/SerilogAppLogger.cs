using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using Serilog;

public class SerilogAppLogger : IAppLogger
{
    public void LogInfo(string message)
        => Log.Information(message);

    public void LogWarning(string message)
        => Log.Warning(message);

    public void LogError(string message, Exception? ex = null)
        => Log.Error(ex, message);

    public void LogFatal(string message, Exception? ex = null)
    => Log.Fatal(ex, message);

    public void LogDebug(string message)
        => Log.Debug(message);
}

