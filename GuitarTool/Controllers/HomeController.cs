using Microsoft.AspNetCore.Mvc;

namespace GuitarTool.Controllers;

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