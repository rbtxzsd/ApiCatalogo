using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;

namespace ApiCatalogo.Shared.Extensions.Filters;

public class ApiLoggingFilter : IActionFilter
{
    private readonly ILogger<ApiLoggingFilter> _logger;
    public ApiLoggingFilter( ILogger<ApiLoggingFilter> logger)
    {
        _logger = logger;
    }
    public void OnActionExecuting(ActionExecutingContext context)
    {
        //Executa antes da action
        _logger.LogInformation($"Verificando ModelState: {context.ModelState.IsValid}");
    }
    public void OnActionExecuted(ActionExecutedContext context)
    {
        //Executa depois da action
        _logger.LogInformation($"{context.HttpContext.Response.StatusCode}"); 

    }
}
