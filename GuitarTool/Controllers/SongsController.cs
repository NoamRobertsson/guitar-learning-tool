using Microsoft.AspNetCore.Mvc;

namespace GuitarTool.Controllers;

public class SongsController : Controller
{
    public IActionResult Index()
    {
        return View(); // Views/
    }
}