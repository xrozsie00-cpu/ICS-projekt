using GameLauncher.BL.Models;
using GameLauncher.DAL.Entities;
namespace GameLauncher.BL.Mappers;

public class GameTitleMapper
{
    // Převod na ListModel 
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

    // Převod na DetailModel 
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
            // Tady mapper vytáhne název studia, pokud je v entitě načtené
            StudioName = entity.Studio?.Name 
        };
    }
}