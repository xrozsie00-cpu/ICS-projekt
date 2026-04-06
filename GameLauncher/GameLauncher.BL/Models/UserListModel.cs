namespace GameLauncher.BL.Models;

public record UserListModel
{
    public Guid Id { get; init; }
    public required string Username { get; init; }
}