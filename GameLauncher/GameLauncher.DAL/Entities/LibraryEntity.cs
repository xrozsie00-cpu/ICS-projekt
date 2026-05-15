using System.ComponentModel.DataAnnotations;

namespace GameLauncher.DAL.Entities;

public record LibraryEntity
{
    [Key]
    public Guid Id { get; set; }
    public required string Name { get; set; }
    
    public Guid UserId { get; set; }
    public UserEntity? Owner { get; set; }

    public ICollection<LibraryGameTitleEntity> LibraryGameTitles { get; set; } = new List<LibraryGameTitleEntity>();
}