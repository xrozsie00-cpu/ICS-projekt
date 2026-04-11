using GameLauncher.DAL.Entities;
using GameLauncher.BL.Models;
using System.Linq; // Needed for collection projections

namespace GameLauncher.BL.Mappers;

public class LibraryMapper
{
    private readonly GameTitleMapper _gameTitleMapper = new();

    public LibraryEntity MapToEntity(LibraryDetailModel model)
    {
        return new LibraryEntity
        {
            Id = model.Id == Guid.Empty ? Guid.NewGuid() : model.Id,
            Name = model.Name,
            UserId = model.UserId
        };
    }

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
            Games = entity.LibraryGameTitles
                .Select(lgt => _gameTitleMapper.MapToListModel(lgt.GameTitle!))
                .ToList()
        };
    }
}
