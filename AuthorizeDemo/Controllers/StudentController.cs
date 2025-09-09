using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]   // ✅ Only logged-in users can access
public class HomeController : Controller
{
    public IActionResult Dashboard()
    {
        return View();
    }
}
