namespace GameLauncher.BL.Models;

public record LibraryDetailModel
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    
    // Tady stačí jen ID a jméno majitele
    public Guid UserId { get; init; }
    public string? UserName { get; init; }

    // Zásadní věc: Seznam her v knihovně (už jako DTOčka, ne Entity!)
    public List<GameTitleListModel> Games { get; init; } = new();
}