using Microsoft.AspNetCore.Mvc;

namespace tool_backend.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Tool() // Views/
    {
        return View();
    }
}