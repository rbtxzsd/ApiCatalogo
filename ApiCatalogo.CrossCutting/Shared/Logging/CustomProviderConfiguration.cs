using Microsoft.Extensions.Logging;

namespace ApiCatalogo.Shared.Logging;

public class CustomLoggerProviderConfiguration 
{
    public LogLevel LogLevel { get; set; }
    public int EventId { get; set; } = 0;
}
