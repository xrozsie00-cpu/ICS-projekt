using System.ComponentModel.DataAnnotations;

namespace GameLauncher.DAL.Entities;

public record LibraryEntity
{
    [Key]
    public Guid Id { get; set; }
    public required string Name { get; set; }
    
    // 1:N relationship - a library belongs to one user.
    public Guid UserId { get; set; }
    public UserEntity? Owner { get; set; }

    // M:N relationship - a library contains many games (through a join entity).
    public ICollection<LibraryGameTitleEntity> LibraryGameTitles { get; set; } = new List<LibraryGameTitleEntity>();
}