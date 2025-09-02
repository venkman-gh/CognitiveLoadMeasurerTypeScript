using CortexAccess;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;

public class CortexLogger : ICortexLogger
{
    private readonly IAppLogger _appLogger;

    public CortexLogger(IAppLogger appLogger)
    {
        _appLogger = appLogger;
    }

    public void LogInfo(string message)
    {
        _appLogger.LogInfo($"[Cortex] {message}");
    }

    public void LogError(string message)
    {
        _appLogger.LogError($"[Cortex] {message}");
    }

    public void LogFatal(string message, Exception? ex = null)
    {
        _appLogger.LogFatal($"[Cortex] {message}", ex);
    }
}
