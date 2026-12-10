using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace ApiCatalogo.Shared.Extensions.Filters;

public class ApiExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ApiExceptionFilter> _logger;
    public ApiExceptionFilter(ILogger<ApiExceptionFilter> logger)
    {
        _logger = logger;
    }
    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "Ocorreu um erro de exceção não tratada: Status code 500");

        context.Result = new ObjectResult("Ocorreu um problema ao tratar a solicitação")
        {
            StatusCode = StatusCodes.Status500InternalServerError
        };
    }
}
