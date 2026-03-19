namespace GameLauncher.BL.Models;

public class LibraryDetailModel
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public Guid UserId { get; set; }
    
    public List<GameTitleListModel> Games { get; set; } = new();
}