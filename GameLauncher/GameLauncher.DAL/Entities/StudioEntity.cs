using System.ComponentModel.DataAnnotations;

namespace GameLauncher.DAL.Entities;

public record StudioEntity
{
    [Key]
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public string? Country { get; set; }

    // Studio vydalo mnoho her
    public ICollection<GameTitleEntity> Games { get; set; } = new List<GameTitleEntity>();
}