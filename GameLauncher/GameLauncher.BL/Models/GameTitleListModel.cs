namespace GameLauncher.BL.Models;

public class GameTitleListModel
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public int PegiRating { get; init; }
    public string? Category { get; init; }
}