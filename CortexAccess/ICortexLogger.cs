using System;

namespace CortexAccess
{
    public interface ICortexLogger
    {
        void LogInfo(string message);
        void LogError(string message);
        void LogFatal(string message, Exception? ex = null);

    }
}
