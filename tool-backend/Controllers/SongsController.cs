using Microsoft.AspNetCore.Mvc;

namespace tool_backend.Controllers;

public class SongsController : Controller
{
    public IActionResult Index()
    {
        return View(); // Views/
    }
}