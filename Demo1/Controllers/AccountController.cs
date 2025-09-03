using Demo.Models;
using Demo.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Demo.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View("Register");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterUserViewModel userViewModel)
        {
            if (ModelState.IsValid)
            {
                // mapping
                var user = new ApplicationUser
                {
                    UserName = userViewModel.UserName,
                    Address = userViewModel.Address,
                    PasswordHash = userViewModel.Password
                };

                // save
                var result = await userManager.CreateAsync(user, userViewModel.Password);

                if (result.Succeeded)
                {
                    // assign to role
                    var res = userManager.AddToRoleAsync(user, "admin");

                    if (res.Result.Succeeded)
                    {
                    }
                    // cookie
                    await signInManager.SignInAsync(user, false);
                    return RedirectToAction("Index", "Home");

                }
                else
                {
                    foreach (var item in result.Errors)
                    {
                        ModelState.AddModelError("", item.Description);
                    }
                }
            }

            return View("Register", userViewModel);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View("Login");
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // require _token 
        public async Task<IActionResult> Login(LoginUserViewModel userViewModel)
        {
            if (ModelState.IsValid)
            {
                // check found
                var user = await userManager.FindByNameAsync(userViewModel.UserName);

                if (user != null)
                {
                    // check password
                    bool success = await userManager.CheckPasswordAsync(user, userViewModel.Password);
                    if (success)
                    {

                        // create cookie
                        //await signInManager.SignInAsync(user, userViewModel.RememberMe);
                        // create cookie with add claim
                        List<Claim> claims = new List<Claim>();
                        claims.Add(new Claim("UserAddress", user?.Address ?? ""));

                        await signInManager.SignInWithClaimsAsync(user, userViewModel.RememberMe, claims);



                        return RedirectToAction("Index", "Home");
                    }
                }
                ModelState.AddModelError("", "Username or Password is Wrong");
            }
            return View("Login", userViewModel);
        }


        [HttpGet]
        public async Task<IActionResult> SignOut()
        {
            await signInManager.SignOutAsync();

            return View("Login");
        }

        public IActionResult TestAuth()
        {
            if (User?.Identity?.IsAuthenticated ?? false)
            {
                string? name = User.Identity.Name;
                var claim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

                Claim? address = User.Claims.FirstOrDefault(c => c.Type == "UserAddress");

                return Content($"OK {name} \n Id : {claim?.Value} \n Address : {address?.Value}");
            }
            else
            {
                return Content("ay haga");
            }
        }
    }
}
