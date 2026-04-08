using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUDExample.Filters.ActionFilters
{
    public class ResponseHeaderFilterFactoryAttribute : Attribute, IFilterFactory
    {
        public bool IsReusable => false;
        private string? key;
        private string? value;
        private int order;

        public ResponseHeaderFilterFactoryAttribute(string Key, string Value, int Order)
            {
           key = Key;
           value = Value;
            order = Order;
        }

        //Controller -> FilterFactory -> Filter
        public IFilterMetadata CreateInstance(IServiceProvider serviceProvider)
        {
            var filter = new ResponseHeaderActionFilter(key, value, order);
            return filter;
        }
    }
    public class ResponseHeaderActionFilter : IAsyncActionFilter, IOrderedFilter
    {
        
        private readonly string _key;
        private readonly string _value;

        public ResponseHeaderActionFilter(string key, string value, int order)
        {
           
            _key = key;
            _value = value;
            Order = order;
        }

        public int Order { get; }

       

        public  async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            
            await next(); //calls the subsequent filter or action method 

            context.HttpContext.Response.Headers[_key] = _value;
        }
    }
}
