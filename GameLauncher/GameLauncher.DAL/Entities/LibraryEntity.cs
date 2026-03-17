using System.ComponentModel.DataAnnotations;

namespace GameLauncher.DAL.Entities;

public record LibraryEntity
{
    [Key]
    public Guid Id { get; set; }
    public required string Name { get; set; }
    
    // Vazba 1:N - Knihovna patří jednomu uživateli
    public Guid UserId { get; set; }
    public UserEntity? Owner { get; set; }

    // Vazba M:N - Knihovna obsahuje mnoho her (přes spojovací entitu)
    public ICollection<LibraryGameTitleEntity> LibraryGameTitles { get; set; } = new List<LibraryGameTitleEntity>();
}