namespace GameLauncher.BL.Models;

public class LibraryDetailModel
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public Guid UserId { get; init; }
    
    // Seznam her v knihovně 
    public List<GameTitleListModel> Games { get; init; } = new();
}