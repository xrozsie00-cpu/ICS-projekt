namespace GameLauncher.BL.Models;

public class GameTitleListModel
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public int PegiRating { get; set; }
    public string? Category { get; set; }
}