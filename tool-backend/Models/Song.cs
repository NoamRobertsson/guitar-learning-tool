namespace tool_backend.Models;

public class Song
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateTime? DateCreated { get; set; } = DateTime.Today;
    public DateTime? DateUpdated { get; set; }
}