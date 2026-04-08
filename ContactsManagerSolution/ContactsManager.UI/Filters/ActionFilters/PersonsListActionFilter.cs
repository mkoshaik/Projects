using CRUDExample.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using ServiceContracts.DTO;
using ServiceContracts.Enums;

namespace CRUDExample.Filters.ActionFilters
{
    public class PersonsListActionFilter : IActionFilter
    {
        private readonly ILogger<PersonsListActionFilter> _logger;
     
        public PersonsListActionFilter(ILogger<PersonsListActionFilter> logger)
        {
            _logger = logger;
        }

        

        public void OnActionExecuted(ActionExecutedContext context)
        {
            _logger.LogInformation("{FilterName}. {Method Name}", nameof(PersonsListActionFilter), 
                nameof(OnActionExecuted));

                PersonsController personsContrller = (PersonsController)
                context.Controller;

            IDictionary<string, object?>? parameters = (IDictionary<string, object?>?) context.HttpContext.Items["arguments"];

            if(parameters!=null)
            {
                if(parameters.ContainsKey("currentSearchBy"))
                {
                   personsContrller.ViewData["currentSearchBy"] = Convert.ToString(parameters["currentSearchBy"]);

                }
                if(parameters.ContainsKey("currentSearchString"))
                {
                   personsContrller.ViewData["currentSearchString"] = Convert.ToString(parameters["currentSearchString"]);

                }
                if(parameters.ContainsKey("currentSortBy"))
                {
                   personsContrller.ViewData["currentSortBy"] = Convert.ToString(parameters["currentSortBy"]);

                }
                else
                {
                    personsContrller.ViewData["currentSortBy"] = nameof(PersonResponse.PersonName);

                }
                if (parameters.ContainsKey("currentSortOrder"))
                {
                    personsContrller.ViewData["currentSortOrder"] = Convert.ToString(parameters["currentSortOrder"]);

                }
                else
                {
                    personsContrller.ViewData["currentSortOrder"] =nameof(SortOrderOptions.ASC);

                }

            }


            //search
            personsContrller.ViewBag.SearchFields = new Dictionary<string, string>()
            {
                {nameof(PersonResponse.PersonName), "Person Name" },
                {nameof(PersonResponse.Address), "Address" },
                {nameof(PersonResponse.Email), "Email" },
                {nameof(PersonResponse.DateOfBirth), "Date of birth" }
            };


        }

        public void OnActionExecuting(ActionExecutingContext context)
        {

            context.HttpContext.Items["arguments"] = 
                context.ActionArguments;
            _logger.LogInformation("{FilterName}. {MethodName}", nameof(PersonsListActionFilter),
                            nameof(OnActionExecuting));
            if (context.ActionArguments.ContainsKey("searchBy")) {
                string? searchBy = Convert.ToString(context.ActionArguments["searchBy"]);
 
                    //validate searchBy parameter value

             if (!string.IsNullOrEmpty(searchBy))
                {
                    var stringOptions = new List<string>()
                 {
                     nameof(PersonResponse.PersonName),
                     nameof(PersonResponse.Email),
                     nameof(PersonResponse.Address),
                     nameof(PersonResponse.Country),
                     nameof(PersonResponse.DateOfBirth),
                     nameof(PersonResponse.Gender),
                 };
                    //update searchBy parameter value
                    if(stringOptions.Any(temp=> temp == searchBy ) == false)
                    {
                        _logger.LogInformation("searchBy acutal value is {searchBy}", searchBy);
                        context.ActionArguments["searchBy"] = nameof(PersonResponse.PersonName);
                        _logger.LogInformation("searchBy updated value is {searchBy}", searchBy);

                    }

                }

            }

            
        }
    }
}
