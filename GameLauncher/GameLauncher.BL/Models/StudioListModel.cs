namespace GameLauncher.BL.Models;

public record StudioListModel
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
}