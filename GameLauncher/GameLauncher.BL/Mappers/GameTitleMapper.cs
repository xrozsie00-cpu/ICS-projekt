using GameLauncher.DAL.Entities;
using GameLauncher.BL.Models;

namespace GameLauncher.BL.Mappers;

public class GameTitleMapper
{
    public GameTitleListModel MapToListModel(GameTitleEntity entity)
    {
        return new GameTitleListModel
        {
            Id = entity.Id,
            Name = entity.Name,
            Category = entity.Category,
            StudioName = entity.Studio?.Name 
        };
    }

    public GameTitleDetailModel MapToDetailModel(GameTitleEntity entity)
    {
        return new GameTitleDetailModel
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            PegiRating = entity.PegiRating,
            Category = entity.Category,
            StudioId = entity.StudioId,
            StudioName = entity.Studio?.Name
        };
    }
}