namespace GameLauncher.BL.Models.QueryModels;

public record LibraryListQueryModel
{
    public string? SearchText { get; init; }
    public string? Name { get; init; }
    public string? OwnerUsername { get; init; }
    public Guid? UserId { get; init; }
    public Guid? GameTitleId { get; init; }
    public int? MinGamesCount { get; init; }
    public int? MaxGamesCount { get; init; }
    public string SortBy { get; init; } = "Name";
    public SortDirection SortDirection { get; init; } = SortDirection.Ascending;
}
