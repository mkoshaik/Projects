using ContactsManager.Core.Domain.IdentityEntities;
using ContactsManager.Core.DTO;
using ContactsManager.Core.Enums;
using CRUDExample.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ContactsManager.UI.Controllers
{
    //[Route("[controller]/[action]")]
    //[AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, 
            RoleManager<ApplicationRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;


        }
        [HttpGet]
        [Authorize("NotAuthorized")]
        public IActionResult Register()
        {
            return View();
        }


        [HttpPost]
        [Authorize("NotAuthorized")]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDTO register)
        {
            //check for validation errors
            if(ModelState.IsValid == false)
            {
                ViewBag.Errors = ModelState.Values.SelectMany(temp => temp.Errors)
                    .SelectMany(temp => temp.ErrorMessage);
                return View(register);
            }

            ApplicationUser user = new ApplicationUser()
            {
                Email = register.Email,
                UserName = register.Email,
                PersonName = register.PersonName,
                PhoneNumber = register.phoneNumber
            };

            //TO DO: store user registeration details into identity database
            IdentityResult result = await _userManager.CreateAsync(user, register.Password!);
            if (result.Succeeded) {
                //check status of radio button
                if(register.UserType == UserTypeOptions.Admin)
                {
                    //Create admin role
                    if(await _roleManager.FindByNameAsync(UserTypeOptions.Admin.ToString()) is null)
                    {
                        ApplicationRole applicationRole = new ApplicationRole() { Name = UserTypeOptions.Admin.ToString()};
                       await _roleManager.CreateAsync(applicationRole);
                    }

                    //Add the new user in admin role
                    await _userManager.AddToRoleAsync(user, UserTypeOptions.Admin.ToString());
                } else
                {
                    //Create user role
                    if (await _roleManager.FindByNameAsync(UserTypeOptions.User.ToString()) is null)
                    {
                        ApplicationRole applicationRole = new ApplicationRole() { Name = UserTypeOptions.User.ToString() };
                        await _roleManager.CreateAsync(applicationRole);
                    }
                    //Add the new user in user role
                    await _userManager.AddToRoleAsync(user, UserTypeOptions.User.ToString());
               
                
                }
                    //Sign in:
                    //note: true will make the cookie presistent 
                    await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction(nameof(PersonsController.Index), "Persons");
            } else
            {
                foreach(IdentityError error in result.Errors)
                {
                    ModelState.AddModelError("Register", error.Description);
                }
            }

            return View(register);  

        }

        [HttpGet]
        [Authorize("NotAuthorized")]

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [Authorize("NotAuthorized")]

        public async Task<IActionResult> Login(LoginDTO loginDTO, string? ReturnUrl)
        {
            if (ModelState.IsValid == false)
            {
                ViewBag.Errors = ModelState.Values.SelectMany(temp =>temp.Errors)
                    .SelectMany(temp => temp.ErrorMessage);
                return View(loginDTO);
            }
           var result = await _signInManager.PasswordSignInAsync(loginDTO.Email, loginDTO.Password, isPersistent: false, 
               lockoutOnFailure: false);
            if (result.Succeeded)
            {
                //Admin
                ApplicationUser user = await _userManager.FindByEmailAsync(loginDTO.Email);
                
                if(user!=null)
                {
                    if(await _userManager.IsInRoleAsync(user, UserTypeOptions.Admin.ToString()))
                     {
                        return RedirectToAction("Index", "Home", new {area="Admin"});   
                     }
                }
                if(!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
                {
                    return LocalRedirect(ReturnUrl); 
                }
                return RedirectToAction(nameof(PersonsController.Index), "Persons");
            }
            ModelState.AddModelError("Login", "invalid email or password");
            return View(loginDTO);
        }

        public async Task<IActionResult> Logout()
        {
            //removing cookie
             await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(PersonsController.Index), "Persons");
        }
        //the expected return type of this validation is json result
        [AllowAnonymous]
        public async Task<IActionResult> AlreadyRegisteredEmail(string? Email)
        {
           ApplicationUser user = await _userManager.FindByEmailAsync(Email);
            if(user == null)
            {
                return Json(true);
            } else
            {
                return Json(false);
            }
        }
    }
}
