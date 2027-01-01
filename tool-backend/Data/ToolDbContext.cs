using Microsoft.EntityFrameworkCore;
using tool_backend.Models;

namespace tool_backend.Data;

public class ToolDbContext : DbContext
{
    public ToolDbContext(DbContextOptions<ToolDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<Song> Songs { get; set; }
}