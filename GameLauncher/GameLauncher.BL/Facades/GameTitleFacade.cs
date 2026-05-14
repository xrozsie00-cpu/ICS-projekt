using GameLauncher.DAL.Entities;
using GameLauncher.DAL.Repositories;
using GameLauncher.BL.Models;
using GameLauncher.BL.Mappers;
using GameLauncher.BL.Models.QueryModels;
using Microsoft.EntityFrameworkCore;

namespace GameLauncher.BL.Facades;

public class GameTitleFacade
{
    private readonly IRepository<GameTitleEntity> _repository;
    private readonly GameTitleMapper _mapper;
    
    public GameTitleFacade(IRepository<GameTitleEntity> repository, GameTitleMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public List<GameTitleListModel> GetGameList()
        => GetGameList(new GameTitleListQueryModel());

    public List<GameTitleListModel> GetGameList(GameTitleListQueryModel queryModel)
    {
        var query = _repository.Get();

        if (!string.IsNullOrWhiteSpace(queryModel.SearchText))
        {
            var pattern = $"%{queryModel.SearchText.Trim()}%";
            query = query.Where(entity =>
                EF.Functions.Like(entity.Name, pattern) ||
                (entity.Description != null && EF.Functions.Like(entity.Description, pattern)) ||
                (entity.Category != null && EF.Functions.Like(entity.Category, pattern)) ||
                (entity.Studio != null && EF.Functions.Like(entity.Studio.Name, pattern)));
        }

        if (!string.IsNullOrWhiteSpace(queryModel.Category))
        {
            query = query.Where(entity => entity.Category == queryModel.Category);
        }

        if (!string.IsNullOrWhiteSpace(queryModel.StudioName))
        {
            var studioPattern = $"%{queryModel.StudioName.Trim()}%";
            query = query.Where(entity => 
                entity.Studio != null && 
                EF.Functions.Like(entity.Studio.Name, studioPattern));
        }
        
        if (queryModel.StudioId.HasValue)
        {
            query = query.Where(entity => entity.StudioId == queryModel.StudioId);
        }

        if (queryModel.MinPegiRating.HasValue)
        {
            query = query.Where(entity => entity.PegiRating >= queryModel.MinPegiRating.Value);
        }

        if (queryModel.MaxPegiRating.HasValue)
        {
            query = query.Where(entity => entity.PegiRating <= queryModel.MaxPegiRating.Value);
        }

        query = ApplySorting(query, queryModel);

        return query
            .Select(entity => new GameTitleListModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Category = entity.Category,
                StudioName = entity.Studio != null ? entity.Studio.Name : null
            })
            .ToList();
    }

    public GameTitleDetailModel? GetGameDetail(Guid id)
    {
        var entity = _repository.Get().FirstOrDefault(e => e.Id == id);
        return entity == null ? null : _mapper.MapToDetailModel(entity);
    }

    public GameTitleDetailModel Create(GameTitleDetailModel model)
    {
        var entity = _mapper.MapToEntity(model);
        _repository.Insert(entity);
        return GetGameDetail(entity.Id)!;
    }

    public GameTitleDetailModel Update(GameTitleDetailModel model)
    {
        var entity = _mapper.MapToEntity(model);
        _repository.Update(entity);
        return GetGameDetail(entity.Id)!;
    }

    public void Delete(Guid id)
    {
        _repository.Delete(id);
    }

    private static IQueryable<GameTitleEntity> ApplySorting(
        IQueryable<GameTitleEntity> query,
        GameTitleListQueryModel queryModel)
    {
        var sortBy = string.IsNullOrWhiteSpace(queryModel.SortBy)
            ? "name"
            : queryModel.SortBy.Trim().ToLowerInvariant();
        var isDescending = queryModel.SortDirection == SortDirection.Descending;

        return sortBy switch
        {
            "category" => isDescending
                ? query.OrderByDescending(entity => entity.Category).ThenBy(entity => entity.Name)
                : query.OrderBy(entity => entity.Category).ThenBy(entity => entity.Name),
            "pegi" or "pegirating" => isDescending
                ? query.OrderByDescending(entity => entity.PegiRating).ThenBy(entity => entity.Name)
                : query.OrderBy(entity => entity.PegiRating).ThenBy(entity => entity.Name),
            "studio" or "studioname" => isDescending
                ? query.OrderByDescending(entity => entity.Studio != null ? entity.Studio.Name : null).ThenBy(entity => entity.Name)
                : query.OrderBy(entity => entity.Studio != null ? entity.Studio.Name : null).ThenBy(entity => entity.Name),
            _ => isDescending
                ? query.OrderByDescending(entity => entity.Name)
                : query.OrderBy(entity => entity.Name)
        };
    }
}
