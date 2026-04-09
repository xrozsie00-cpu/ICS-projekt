namespace GameLauncher.BL.Models;

public record UserDetailModel
{
    public Guid Id { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public required string Username { get; init; }
    public required string Email { get; init; }
    
    // Seznam knihoven patřících uživateli
    public List<LibraryListModel> Libraries { get; init; } = new();
}