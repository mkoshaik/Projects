using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUDExample.Filters.ExceptionFilters
{
    public class HandledExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<HandledExceptionFilter> _logger;
        private readonly IHostEnvironment _hostEnvironment;

        public HandledExceptionFilter(ILogger<HandledExceptionFilter> logger, IHostEnvironment hostEnvironment)
        {
            _logger = logger;
            _hostEnvironment = hostEnvironment;
        }
        public void OnException(ExceptionContext context)
        {
            _logger.LogError(
                "Exception Filter {FilterName}.{MethodName}\n{ExceptionType}: {ExceptionMessage}",
                nameof(HandledExceptionFilter),
                nameof(OnException),
                context.Exception.GetType().ToString(),
                context.Exception.Message);

            if(_hostEnvironment.IsDevelopment())
            //short-circuiting the filter pipeline
            context.Result = new ContentResult()
            {
                Content = context.Exception.Message,
                StatusCode = 500
            };


        }
    }
}
