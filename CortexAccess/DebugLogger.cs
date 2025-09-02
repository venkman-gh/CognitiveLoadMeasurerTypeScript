using System;
using System.Diagnostics;
using System.IO;

namespace CortexAccess
{
    internal class DebugLogger : ICortexLogger
    {
        public void LogInfo(string message)
        {
#if DEBUG
            if (IsConsoleAttached())
                Console.WriteLine($"[Cortex:INFO] {message}");
            else
                Debug.WriteLine($"[Cortex:INFO] {message}");
#endif
        }

        public void LogError(string message)
        {
#if DEBUG
            if (IsConsoleAttached())
                Console.Error.WriteLine($"[Cortex:ERROR] {message}");
            else
                Debug.WriteLine($"[Cortex:ERROR] {message}");
#endif
        }

        public void LogFatal(string message, Exception? ex = null)
        {
#if DEBUG
            var fullMessage = ex != null
                ? $"{message}{Environment.NewLine}{ex}"
                : message;

            if (IsConsoleAttached())
                Console.Error.WriteLine($"[Cortex:FATAL] {fullMessage}");
            else
                Debug.WriteLine($"[Cortex:FATAL] {fullMessage}");
#endif
        }

        private static bool IsConsoleAttached()
        {
            try
            {
                return Console.OpenStandardOutput(1) != Stream.Null;
            }
            catch
            {
                return false;
            }
        }


    }

}
