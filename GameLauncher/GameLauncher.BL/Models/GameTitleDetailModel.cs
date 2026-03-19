namespace GameLauncher.BL.Models;

public class GameTitleDetailModel
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public int PegiRating { get; init; }
    public string? Category { get; init; }
    
    public Guid? StudioId { get; init; }
    public string? StudioName { get; init; } // Zde stačí název(kdyžtak změnime)
}