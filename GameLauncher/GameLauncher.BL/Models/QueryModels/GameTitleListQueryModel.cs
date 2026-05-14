namespace GameLauncher.BL.Models.QueryModels;

public record GameTitleListQueryModel
{
    public string? SearchText { get; init; }
  
    public string? Category { get; init; }
    public string? StudioName { get; init; }
    public Guid? StudioId {  get; init; }

    public int? MinPegiRating { get; init; }
    public int? MaxPegiRating { get; init; }
    public string SortBy { get; init; } = "Name";
    public SortDirection SortDirection { get; init; } = SortDirection.Ascending;
}
