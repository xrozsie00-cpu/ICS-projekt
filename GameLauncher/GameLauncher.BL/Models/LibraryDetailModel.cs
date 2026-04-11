namespace GameLauncher.BL.Models;

public record LibraryDetailModel
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    
    // Only owner ID and username are needed here.
    public Guid UserId { get; init; }
    public string? UserName { get; init; }

    // Key part: games in the library represented as DTO models, not entities.
    public List<GameTitleListModel> Games { get; init; } = new();
}