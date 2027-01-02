using System.ComponentModel.DataAnnotations;

namespace GuitarTool.Models;

public class Song
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Can not create a song with no name")]
    public string Name { get; set; } = "";
    
    public DateTime? DateCreated { get; set; } = DateTime.UtcNow;
    public DateTime? DateUpdated { get; set; }
}