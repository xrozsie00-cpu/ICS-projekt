using GameLauncher.DAL.Entities;
using GameLauncher.BL.Models;
using System.Linq;

namespace GameLauncher.BL.Mappers;

public class StudioMapper
{
    // Potřebujeme mapper her pro prevod her v kolekci
    private readonly GameTitleMapper _gameTitleMapper = new();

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
            // Projdeme hry od studia a převedeme je na ListModely
            Games = entity.Games.Select(g => _gameTitleMapper.MapToListModel(g)).ToList()
        };
    }
}