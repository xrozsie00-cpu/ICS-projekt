using GameLauncher.BL.Models;
using GameLauncher.DAL.Entities;

namespace GameLauncher.BL.Mappers;

public class LibraryMapper
{
    private readonly GameTitleMapper _gameTitleMapper = new();

    public LibraryDetailModel MapToDetailModel(LibraryEntity entity)
    {
        return new LibraryDetailModel
        {
            Id = entity.Id,
            Name = entity.Name,
            UserId = entity.UserId,
            // Mapování kolekce her přes spojovací entitu LibraryGameTitle
            Games = entity.LibraryGameTitles
                .Select(lgt => _gameTitleMapper.MapToListModel(lgt.GameTitle))
                .ToList()
        };
    }
}