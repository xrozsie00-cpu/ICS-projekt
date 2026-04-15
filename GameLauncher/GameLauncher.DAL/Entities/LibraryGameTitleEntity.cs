using System.ComponentModel.DataAnnotations;

namespace GameLauncher.DAL.Entities;

public record LibraryGameTitleEntity
{
    [Key]
    public Guid Id { get; set; }
    public Guid LibraryId { get; set; }
    public Guid GameTitleId { get; set; }

    public required GameTitleEntity GameTitle { get; set; }
    public required LibraryEntity Library { get; set; }

}