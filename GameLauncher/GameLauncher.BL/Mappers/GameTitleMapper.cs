using GameLauncher.BL.Models;
using GameLauncher.DAL.Entities;
namespace GameLauncher.BL.Mappers;

public class GameTitleMapper
{
    public GameTitleListModel MapToListModel(GameTitleEntity entity)
    {
        return new GameTitleListModel
        {
            Id = entity.Id,
            Name = entity.Name,
            PegiRating = entity.PegiRating,
            Category = entity.Category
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