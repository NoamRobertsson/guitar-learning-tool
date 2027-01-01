using GuitarTool.Data;
using Microsoft.AspNetCore.Mvc;

namespace GuitarTool.Controllers;

public class SongsController : Controller
{
    private readonly ToolDbContext _context;

    public SongsController(ToolDbContext context)
    {
        _context = context;
    }
    
    public IActionResult Index()
    {
        var songs = _context.Songs.OrderBy(song => song.Name).ToList();
        return View(songs); //Views/Songs
    }
}