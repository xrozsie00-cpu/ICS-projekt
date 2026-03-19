namespace GameLauncher.BL.Models;

public class StudioDetailModel
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public string? Country { get; set; }
    
    public List<GameTitleListModel> Games { get; set; } = new();
}