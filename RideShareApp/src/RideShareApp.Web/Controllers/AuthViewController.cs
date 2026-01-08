using Microsoft.AspNetCore.Mvc;

namespace RideShareApp.Web.Controllers;

/// <summary>
/// Authentication views controller - serves login/register pages
/// </summary>
public class AccountController : Controller
{
    /// <summary>
    /// Login page
    /// </summary>
    [HttpGet("/login")]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Dashboard");
        }
        return View();
    }
    
    /// <summary>
    /// Register page
    /// </summary>
    [HttpGet("/register")]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Dashboard");
        }
        return View();
    }
}
