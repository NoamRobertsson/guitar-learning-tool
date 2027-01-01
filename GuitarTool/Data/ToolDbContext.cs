using Microsoft.EntityFrameworkCore;
using GuitarTool.Models;

namespace GuitarTool.Data;

public class ToolDbContext : DbContext
{
    public ToolDbContext(DbContextOptions<ToolDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<Song> Songs { get; set; }
}