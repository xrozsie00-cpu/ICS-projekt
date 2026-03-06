using System.ComponentModel.DataAnnotations;

namespace GameLauncher.DAL.Entities;

public record UserEntity
{
    [Key]
    public Guid Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public required string Username { get; set; }
    public required string Email { get; set; }

    // Uživatel může mít více knihoven
    public ICollection<LibraryEntity> Libraries { get; set; } = new List<LibraryEntity>();
}