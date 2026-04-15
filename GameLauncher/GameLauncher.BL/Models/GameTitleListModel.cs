namespace GameLauncher.BL.Models;

public record GameTitleListModel
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public string? StudioName { get; init; }
    public string? Category { get; init; }
}