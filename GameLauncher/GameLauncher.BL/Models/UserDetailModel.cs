namespace GameLauncher.BL.Models;

public class UserDetailModel
{
    public Guid Id { get; set; }
    public required string Username { get; set; }
    public required string Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    
    public List<LibraryDetailModel> Libraries { get; set; } = new();
}