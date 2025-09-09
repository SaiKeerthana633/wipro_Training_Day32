using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Authorize] // by default, everything requires authentication
public class AccountController : Controller
{
    // 🔹 Show Login Page
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login() => View();

    // 🔹 Handle Login Form Submit
    [AllowAnonymous] 
    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        // Fake user list
        var users = new Dictionary<string, string>
        {
            { "admin", "123" },
            { "user1", "111" },
            { "user2", "222" }
        };

        if (users.ContainsKey(username) && users[username] == password)
        {
            // Add claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, username == "admin" ? "Admin" : "User")
            };

            // Create identity + principal
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            // Sign in
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Dashboard", "Home"); // redirect after login
        }

        ViewBag.Error = " Invalid Username or Password!";
        return View();
    }

    // 🔹 Logout only allowed if logged in
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login", "Account");
    }

    // 🔹 Unauthorized Page
    [AllowAnonymous]
    public IActionResult AccessDenied() => View();
}
