namespace GameLauncher.BL.Models.QueryModels;

public record StudioListQueryModel
{
    public string? SearchText { get; init; }
    public string? Name { get; init; }
    public string? Description { get; init; }
    public string? Country { get; init; }
    public int? MinGamesCount { get; init; }
    public int? MaxGamesCount { get; init; }
    public string SortBy { get; init; } = "Name";
    public SortDirection SortDirection { get; init; } = SortDirection.Ascending;
}
