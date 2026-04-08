using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CRUDExample.Controllers
{
    public class HomeController : Controller
    {
        [Route("Error")]
        [AllowAnonymous]
        public IActionResult Error()
        {
            IExceptionHandlerPathFeature? exceptionPath =
              HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            if(exceptionPath!=null && exceptionPath.Error != null)
            {
                ViewBag.ErrorMessage = exceptionPath.Error.Message;
            }
            return View();
        }
    }
}
