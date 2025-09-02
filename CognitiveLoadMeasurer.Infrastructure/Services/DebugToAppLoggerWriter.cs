using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using System.Text;

namespace CognitiveLoadMeasurer.Infrastructure.Services
{
    /// <summary>
    /// A custom TextWriter that redirects System.Diagnostics.Debug output (e.g., XAML binding warnings)
    /// to the application's IAppLogger implementation.
    /// 
    /// This is used to surface otherwise silent issues in MAUI XAML bindings that only appear in the
    /// Visual Studio Output window. By routing them through your logger (e.g., Serilog), you gain the
    /// ability to persist and review these messages in log files, telemetry, or CI pipelines.
    /// 
    /// Recommended for DEBUG builds only. Register in MauiProgram.cs like this:
    /// 
    /// <code>
    /// #if DEBUG
    /// var logger = builder.Services.BuildServiceProvider().GetRequiredService&lt;IAppLogger&gt;();
    /// Debug.Listeners.Add(new TextWriterTraceListener(new DebugToAppLoggerWriter(logger)));
    /// PresentationTraceSources.DataBindingSource.Switch.Level = SourceLevels.Warning;
    /// #endif
    /// </code>
    /// </summary>
    public class DebugToAppLoggerWriter : TextWriter
    {
        private readonly IAppLogger _logger;

        public DebugToAppLoggerWriter(IAppLogger logger)
        {
            _logger = logger;
        }

        public override void WriteLine(string? value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                _logger.LogDebug("[XAML Binding] " + value.Trim());
            }
        }

        public override void Write(string? value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                _logger.LogDebug("[XAML Binding] " + value.Trim());
            }
        }

        public override Encoding Encoding => Encoding.UTF8;
    }
}
