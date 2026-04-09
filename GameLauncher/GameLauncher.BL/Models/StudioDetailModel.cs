namespace GameLauncher.BL.Models;

public record StudioDetailModel
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public string? Country { get; init; }
    
    // Seznam her, které studio vydalo
    public List<GameTitleListModel> Games { get; init; } = new();
}