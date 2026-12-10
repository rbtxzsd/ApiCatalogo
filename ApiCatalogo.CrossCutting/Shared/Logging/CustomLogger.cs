using Microsoft.Extensions.Logging;

namespace ApiCatalogo.Shared.Logging;

public class CustomLogger : ILogger
{
    readonly string LoggerName;
    readonly CustomLoggerProviderConfiguration Config;

    public CustomLogger(string loggerName, CustomLoggerProviderConfiguration config)
    {
        LoggerName = loggerName;
        Config = config; 
        
    }
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull
    {
        return null;
    }

    public bool IsEnabled(LogLevel logLevel)
    {
        return logLevel == Config.LogLevel;
    }

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        var message = $"{logLevel.ToString()} : {eventId.Id} - {formatter(state, exception)}";
        Console.WriteLine(message);
    }
}

