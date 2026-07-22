using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using WebApplication7.Models;

namespace WebApplication7.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Registration form)
        {
            if (ModelState.IsValid)
            {
                User user = new User { UserName = form.name, UserPassword = form.password, UserRole = form.role };
                _db.myUsers.Add(user);
                _db.SaveChanges();

                // Redirecting to the Login GET action method cleanly
                return RedirectToAction("Login");
            }

            ModelState.AddModelError("", "Registration failed");
            return View(form);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Login form)
        {
            var data = _db.myUsers.FirstOrDefault(user => user.UserName == form.name && user.UserPassword == form.password);

            if (data != null)
            {
                // 1. Create the security claims checklist containing user details
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, data.UserName),
                    new Claim(ClaimTypes.Role, data.UserRole),
                    new Claim(ClaimTypes.NameIdentifier, data.UserId.ToString()) // This matches User.FindFirstValue
                };

                // 2. Wrap those claims inside a Cookie Identity scheme
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                // 3. Issue the encrypted cookie directly to the user's browser
                HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity)).Wait();

                // 4. FIX: Redirect to Action requires (ActionName, ControllerName) split up
                return RedirectToAction("GetAllData", "Product");
            }

            ModelState.AddModelError("", "Invalid username or password");
            return View(form);
        }

        // Added a SignOut action method to clear out cookies cleanly
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}