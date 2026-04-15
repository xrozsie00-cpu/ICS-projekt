using GameLauncher.DAL.Entities;
using GameLauncher.BL.Models;
using System.Linq;

namespace GameLauncher.BL.Mappers;

public class StudioMapper
{
    private readonly GameTitleMapper _gameTitleMapper = new();

    public StudioEntity MapToEntity(StudioDetailModel model)
    {
        return new StudioEntity
        {
            Id = model.Id == Guid.Empty ? Guid.NewGuid() : model.Id,
            Name = model.Name,
            Description = model.Description,
            Country = model.Country
        };
    }

    public StudioListModel MapToListModel(StudioEntity entity)
    {
        return new StudioListModel
        {
            Id = entity.Id,
            Name = entity.Name
        };
    }

    public StudioDetailModel MapToDetailModel(StudioEntity entity)
    {
        return new StudioDetailModel
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            Country = entity.Country,
            Games = entity.Games.Select(g => _gameTitleMapper.MapToListModel(g)).ToList()
        };
    }
}
