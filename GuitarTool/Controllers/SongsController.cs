using GuitarTool.Data;
using GuitarTool.Models;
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Song song)
    {
        if (!ModelState.IsValid)
        {
            return View(song);
        }

        _context.Songs.Add(song);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
}