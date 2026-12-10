using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace ApiCatalogo.Shared.Logging;

public class CustomerLoggerProvider : ILoggerProvider
{
     readonly CustomLoggerProviderConfiguration customLoggerProviderConfiguration;

     readonly ConcurrentDictionary<string, CustomLogger> loggers = new ConcurrentDictionary<string, CustomLogger>();
    public CustomerLoggerProvider(CustomLoggerProviderConfiguration configuration)
    {
        customLoggerProviderConfiguration = configuration;
    }

    public ILogger CreateLogger(string categoryName)
    {
        return loggers.GetOrAdd(categoryName, name => new CustomLogger (name, customLoggerProviderConfiguration));
    }

    public void Dispose()
    {
        loggers.Clear();
    }
}
