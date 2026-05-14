namespace GameLauncher.BL.Models;

public record LibraryDetailModel
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    
    public Guid UserId { get; init; }
    public string? UserName { get; init; }

    public List<GameTitleListModel> Games { get; init; } = new();
}