using System.Text.Json;
using System.Text.Json.Serialization;

namespace ApiCatalogo.Domain.Logging;

public class ErrorDetails
{
    public int StatusCode { get; set; }
    public string? Details { get; set; }
    public string? Trace { get; set; }
    public override string ToString()
    {
        return JsonSerializer.Serialize(this);
    }

}
