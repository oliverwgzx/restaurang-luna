using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net.Sockets;

namespace RestaurangLunaMvc.Filter
{
    public class ApiErrorFilter : IExceptionFilter
    {
        private readonly ILogger<ApiErrorFilter> _logger;

        public ApiErrorFilter(ILogger<ApiErrorFilter> logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            _logger.LogError("Filter caught exception: {ExceptionType} - {Message}",
              context.Exception.GetType().Name, context.Exception.Message);


            if (context.Exception is HttpRequestException ||
                context.Exception is TaskCanceledException ||
                context.Exception is SocketException ||
                (context.Exception.InnerException is HttpRequestException) ||
                (context.Exception.InnerException is SocketException))
            {
                _logger.LogWarning("API failure detected, redirecting to error page");

                context.Result = new RedirectResult("/Home/Index?message=api-unavailable");
                context.ExceptionHandled = true;
            }
        }
    }
}
