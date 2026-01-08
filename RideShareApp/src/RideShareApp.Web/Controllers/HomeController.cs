using Microsoft.AspNetCore.Mvc;

namespace RideShareApp.Web.Controllers;

/// <summary>
/// Home controller for web pages
/// </summary>
public class HomeController : Controller
{
    /// <summary>
    /// Home page with search and features
    /// </summary>
    public IActionResult Index()
    {
        return View();
    }
    
    /// <summary>
    /// Error page
    /// </summary>
    [Route("/Error")]
    public IActionResult Error()
    {
        return View();
    }
}
