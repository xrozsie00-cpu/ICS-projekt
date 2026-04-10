using GameLauncher.DAL.Entities;
using GameLauncher.BL.Models;

namespace GameLauncher.BL.Mappers;

public class GameTitleMapper
{
    public GameTitleEntity MapToEntity(GameTitleDetailModel model)
    {
        return new GameTitleEntity
        {
            Id = model.Id == Guid.Empty ? Guid.NewGuid() : model.Id,
            Name = model.Name,
            Description = model.Description,
            PegiRating = model.PegiRating,
            Category = model.Category,
            StudioId = model.StudioId
        };
    }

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
