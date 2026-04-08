using CRUDExample.Filters.ActionFilters;
using CRUDExample.Filters.AuthorizationFilters;
using CRUDExample.Filters.ExceptionFilters;
using CRUDExample.Filters.ResourceFilters;
using CRUDExample.Filters.ResultFilters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Rotativa.AspNetCore;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;
using Services;
namespace CRUDExample.Controllers
{
    //route token
    [Route("[controller]")]
    //[TypeFilter(typeof(ResponseHeaderActionFilter), Arguments = new object[]
    //    {
    //        "My-Custom-Controller-Key",
    //        "My-Custom-Controller-Value", 3
    //    }, Order = 3)]
    [ResponseHeaderFilterFactory("My-Custom-Controller-Key-From-Attribute", "My-Custom-Controller-Value-From-Attribute", 2)]
    //[TypeFilter(typeof(HandledExceptionFilter))]
    public class PersonsController : Controller
    {
        //private fields
        private readonly IPersonsAdderService _personsAdderService;
        private readonly IPersonsUpdaterService _personsUpdaterService;
        private readonly IPersonsDeleterService _personsDeleterService;
        private readonly IPersonsGetterService _personsGetterService;
        private readonly IPersonsSorterService _personsSorterService;
        private readonly ICountriesService _countriesService;
        private readonly ILogger<PersonsController> _logger;

        //constructor
        public PersonsController(IPersonsAdderService personsAdderService, IPersonsDeleterService personsDeleterService,
            IPersonsGetterService personsGetterService, IPersonsSorterService personsSorterService, IPersonsUpdaterService personsUpdaterService, ICountriesService countriesService, ILogger<PersonsController> logger)
        {
            _personsAdderService = personsAdderService;
            _personsDeleterService = personsDeleterService;
            _personsGetterService = personsGetterService;
            _personsSorterService = personsSorterService;
            _personsUpdaterService = personsUpdaterService;
            _countriesService = countriesService;
            _logger = logger;
        }
        
        [Route("[action]")]
        [Route("/")]
        [TypeFilter(typeof(PersonsListActionFilter), Order = 4)]
       
        [ResponseHeaderFilterFactory("My-Custom-Key-From-Action-Attribute", "My-Custom-Value-From-Action-Attribute", 2)]
        [TypeFilter(typeof(PersonsListActionFilter))]


        public async Task<IActionResult> Index(string? searchBy, string? searchString,
           string sortBy = nameof(PersonResponse.PersonName),
          SortOrderOptions sortOrder = SortOrderOptions.ASC)

        {

            _logger.LogInformation("we reached the index action method of personsController");
            _logger.LogDebug($"searchBy: {searchBy}, searchString: {searchString} " +
                $"sortBy: {sortBy}, sortOrder: {sortOrder}");
            
           

            List<PersonResponse> persons =
            await _personsGetterService.GetFilteredPerson(searchBy, searchString);
            //edited in filters method OnActionExecuted
            //ViewBag.currentSearchBy = searchBy;
            //ViewBag.currentSearchString = searchString;

            //sort
            List<PersonResponse> sortedList =
            await _personsSorterService.GetSortedPersons(persons, sortBy, sortOrder);
            //edited in filters method OnActionExecuted
            //ViewBag.currentSortBy = sortBy;
            //ViewBag.currentSortOrder = sortOrder.ToString();
            return View(sortedList);
        }


        //executes when user clicks on create person hyper link
        [Route("[action]")]
        [HttpGet]

        public async Task<IActionResult> Create()
        {
            List<CountryResponse> countriesList = 
               await _countriesService.GetAllCountries();
            ViewBag.countries = countriesList.Select(temp => new SelectListItem()
            {
                Text = temp.CountryName,
                Value = temp.CountryID.ToString(),
            });

            new SelectListItem() { Text = "", Value = "" };
            return View();
        }

        [Route("[action]")]
        [HttpPost]
        [TypeFilter(typeof(PersonCreateAndEditPostActionFilter))]

        //receiving all form fields through model binding(personAddRequest)
        //object
        //[TypeFilter(typeof(FeatureDisabledResourceFilter),Arguments = new object[] {false})]
        public async Task<IActionResult> Create(PersonAddRequest personRequest)
        {
            if (!ModelState.IsValid)
            {
                List<CountryResponse> countriesList = await _countriesService.GetAllCountries();
                ViewBag.countries = countriesList.Select(temp => new SelectListItem()
                {
                    Text = temp.CountryName,
                    Value = temp.CountryID.ToString()
                });
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage).ToList();

                return View(personRequest);
            }

            await _personsAdderService.AddPerson(personRequest);
            return RedirectToAction("Index", "Persons");
        }

        [HttpGet]
        [Route("[action]/{personID}")] //ex: persons/edit/1
        [TypeFilter(typeof(TokenResultFilter))]
        public async Task<IActionResult> Edit(Guid personID)
        {
            PersonResponse? PersonResponse =
                await _personsGetterService.GetPersonByID(personID);

            if(PersonResponse == null)
            {
                return RedirectToAction("Index");
            }

            PersonUpdateRequest personUpdateRequest = 
                PersonResponse.ToPersonUpdateRequest();

            List<CountryResponse> countriesList =
               await _countriesService.GetAllCountries();
            ViewBag.countries = countriesList.Select(temp => new SelectListItem()
            {
                Text = temp.CountryName,
                Value = temp.CountryID.ToString(),
            });
            return View(personUpdateRequest);
        }

        [HttpPost]
        [Route("[action]/{personID}")] //ex: persons/edit/1
        [TypeFilter(typeof(PersonCreateAndEditPostActionFilter))]
        [TypeFilter(typeof(TokenAuthorizationFilter))]

        public async Task<IActionResult> Edit(PersonUpdateRequest personRequest)
        {
            PersonResponse? personResponse =
             await _personsGetterService.GetPersonByID(personRequest.PersonID);
            if (personResponse == null)
            {
                return RedirectToAction("Index");
            }

           
            
                PersonResponse? updatePerson = 
               await _personsUpdaterService.UpdatePerson(personRequest);
                return RedirectToAction("Index");
            

        }

        [HttpGet]
        [Route("[action]/{personID}")]

        public async Task<IActionResult> Delete(Guid? personID)
        {
            PersonResponse? personResponse =
         await _personsGetterService.GetPersonByID(personID);
            if(personResponse == null)
                return RedirectToAction("Index");

            return View(personResponse);
        }

        [HttpPost]
        [Route("[action]/{personID}")]

        public async Task<IActionResult> Delete(PersonUpdateRequest personUpdateRequest)
        {
            PersonResponse? personResponse =
            await _personsGetterService.GetPersonByID(personUpdateRequest.PersonID);
            if(personResponse == null)
                return RedirectToAction("Index");

            await _personsDeleterService.DeletePerson(personUpdateRequest.PersonID);
            return RedirectToAction("Index");
        }

        [Route("PersonsPDF")]
        public async Task<IActionResult> PersonsPDF()
        {
            //Get list of persons
           List<PersonResponse> persons = await _personsGetterService.GetAllPersons();

            //return view as pdf
            return new ViewAsPdf("PersonsPDF", persons, ViewData)
            {
                PageMargins = new Rotativa.AspNetCore.Options.Margins()
                {
                    Top = 20,
                    Bottom = 20,
                    Left = 20,
                    Right = 20
                },
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Landscape

            };
        }

        [Route("PersonsCSV")]
        public async Task<IActionResult> PersonsCSV()
        {
            MemoryStream stream = await _personsGetterService.GetPersonsCSV();
            return File(stream, "application/octet-stream", "persons.csv");

        }
        [Route("PersonsExcel")]
        public async Task<IActionResult> PersonsExcel()
        {
            MemoryStream stream = await _personsGetterService.GetPersonsExcel();
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "persons.xlsx");

        }
    
    }
}
