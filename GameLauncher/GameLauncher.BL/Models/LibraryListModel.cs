namespace GameLauncher.BL.Models;

public record LibraryListModel
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
}