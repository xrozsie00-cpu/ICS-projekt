namespace GameLauncher.BL.Models;

public class StudioListModel
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Country { get; set; }
}