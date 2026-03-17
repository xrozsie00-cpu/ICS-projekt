using System.ComponentModel.DataAnnotations;

namespace GameLauncher.DAL.Entities;

public record GameTitleEntity
{
    [Key]
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public int PegiRating { get; set; }
    public string? Category { get; set; }

    public Guid? StudioId { get; set; }
    public StudioEntity? Studio { get; set; }
    public ICollection<LibraryGameTitleEntity> LibraryGameTitles { get; set; } = new List<LibraryGameTitleEntity>();
}