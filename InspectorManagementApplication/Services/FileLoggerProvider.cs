
using Microsoft.Extensions.Logging;

namespace InspectorManagementApplication.Services;

public sealed class FileLoggerProvider : ILoggerProvider
{
    private readonly string _filePath;
    private readonly object _lock = new();

    public FileLoggerProvider(string filePath)
    {
        _filePath = filePath;

        string? directory = Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    public ILogger CreateLogger(string categoryName)
    {
        return new FileLogger(categoryName, _filePath, _lock);
    }

    public void Dispose()
    {
    }

    private sealed class FileLogger : ILogger
    {
        private readonly string _categoryName;
        private readonly string _filePath;
        private readonly object _lock;

        public FileLogger(
            string categoryName,
            string filePath,
            object lockObject)
        {
            _categoryName = categoryName;
            _filePath = filePath;
            _lock = lockObject;
        }

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull
        {
            return null;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return logLevel != LogLevel.None;
        }

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
                return;

            string message = formatter(state, exception);

            string logEntry =
                $"{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss.fff zzz} " +
                $"[{logLevel}] [{_categoryName}] " +
                $"{message}";

            if (exception != null)
            {
                logEntry += Environment.NewLine +
                    exception;
            }

            lock (_lock)
            {
                try
                {
                    File.AppendAllText(
                        _filePath,
                        logEntry + Environment.NewLine);
                }
                catch (IOException)
                {
                    // Logging must never bring down the application.
                }
                catch (UnauthorizedAccessException)
                {
                    // The private app-data directory may be unavailable during shutdown.
                }
            }
        }
    }
}
