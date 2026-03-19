namespace GameLauncher.BL.Models;

public class GameTitleDetailModel
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public int PegiRating { get; set; }
    public string? Category { get; set; }
    
    public Guid? StudioId { get; set; }
    public string? StudioName { get; set; } 
}