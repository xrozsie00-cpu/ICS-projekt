using GameLauncher.DAL.Entities;
using GameLauncher.BL.Models;
using System.Linq; // Důležité pro práci s kolekcemi

namespace GameLauncher.BL.Mappers;

public class LibraryMapper
{
    // Mapper knihovny si volá na pomoc mapper her, aby uměl převést i ten seznam uvnitř
    private readonly GameTitleMapper _gameTitleMapper = new();

    public LibraryListModel MapToListModel(LibraryEntity entity)
    {
        return new LibraryListModel
        {
            Id = entity.Id,
            Name = entity.Name
        };
    }

    public LibraryDetailModel MapToDetailModel(LibraryEntity entity)
    {
        return new LibraryDetailModel
        {
            Id = entity.Id,
            Name = entity.Name,
            UserId = entity.UserId,
            UserName = entity.Owner?.Username, 
            
            // Tady projdeme všechny hry z DB entity a přesuneme je do malých ListModelů
            Games = entity.LibraryGameTitles
                .Select(lgt => _gameTitleMapper.MapToListModel(lgt.GameTitle!))
                .ToList()
        };
    }
}