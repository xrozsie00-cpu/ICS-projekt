namespace GameLauncher.BL.Models;

public record UserListQueryModel
{
    public string? SearchText { get; init; }
    public string? EmailDomain { get; init; }


    public string SortBy { get; init; } = "Username";
    public SortDirection SortDirection { get; init; } = SortDirection.Ascending;
}
