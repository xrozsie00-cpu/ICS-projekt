using GameLauncher.DAL.Entities;
using GameLauncher.DAL.Repositories;
using GameLauncher.BL.Models;
using GameLauncher.BL.Mappers;
using GameLauncher.BL.Models.QueryModels;
using Microsoft.EntityFrameworkCore;

namespace GameLauncher.BL.Facades;

public class StudioFacade
{
    private readonly IRepository<StudioEntity> _repository;
    private readonly StudioMapper _mapper;

    public StudioFacade(IRepository<StudioEntity> repository, StudioMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public List<StudioListModel> GetStudioList()
        => GetStudioList(new StudioListQueryModel());

    public List<StudioListModel> GetStudioList(StudioListQueryModel queryModel)
    {
        var query = _repository.Get();

        if (!string.IsNullOrWhiteSpace(queryModel.SearchText))
        {
            //trim removes text spaces
            var pattern = $"%{queryModel.SearchText.Trim()}%";
            
            query = query.Where(entity =>
                EF.Functions.Like(entity.Name, pattern) ||
                (entity.Description != null && EF.Functions.Like(entity.Description, pattern)) ||
                (entity.Country != null && EF.Functions.Like(entity.Country, pattern)));
        }

        if (!string.IsNullOrWhiteSpace(queryModel.Name))
        {
            var pattern = $"%{queryModel.Name.Trim()}%";
            query = query.Where(entity => EF.Functions.Like(entity.Name, pattern));
        }

        if (!string.IsNullOrWhiteSpace(queryModel.Description))
        {
            var pattern = $"%{queryModel.Description.Trim()}%";
            query = query.Where(entity => entity.Description != null && EF.Functions.Like(entity.Description, pattern));
        }

        if (!string.IsNullOrWhiteSpace(queryModel.Country))
        {
            query = query.Where(entity => entity.Country == queryModel.Country);
        }

        if (queryModel.MinGamesCount.HasValue)
        {
            query = query.Where(entity => entity.Games.Count >= queryModel.MinGamesCount.Value);
        }

        if (queryModel.MaxGamesCount.HasValue)
        {
            query = query.Where(entity => entity.Games.Count <= queryModel.MaxGamesCount.Value);
        }

        query = ApplySorting(query, queryModel);

        return query
            .Select(entity => new StudioListModel
            {
                Id = entity.Id,
                Name = entity.Name
            })
            .ToList();
    }

    public StudioDetailModel? GetStudioDetail(Guid id)
    {
        var entity = _repository.Get().FirstOrDefault(e => e.Id == id);
        return entity == null ? null : _mapper.MapToDetailModel(entity);
    }

    public StudioDetailModel Create(StudioDetailModel model)
    {
        var entity = _mapper.MapToEntity(model);
        _repository.Insert(entity);
        return GetStudioDetail(entity.Id)!;
    }

    public StudioDetailModel Update(StudioDetailModel model)
    {
        var entity = _mapper.MapToEntity(model);
        _repository.Update(entity);
        return GetStudioDetail(entity.Id)!;
    }

    public void Delete(Guid id)
    {
        _repository.Delete(id);
    }

    private static IQueryable<StudioEntity> ApplySorting(
        IQueryable<StudioEntity> query,
        StudioListQueryModel queryModel)
    {
        var sortBy = string.IsNullOrWhiteSpace(queryModel.SortBy)
            ? "name"
            : queryModel.SortBy.Trim().ToLowerInvariant();
        var isDescending = queryModel.SortDirection == SortDirection.Descending;

        return sortBy switch
        {
            "country" => isDescending
                ? query.OrderByDescending(entity => entity.Country).ThenBy(entity => entity.Name)
                : query.OrderBy(entity => entity.Country).ThenBy(entity => entity.Name),
            "gamescount" => isDescending
                ? query.OrderByDescending(entity => entity.Games.Count).ThenBy(entity => entity.Name)
                : query.OrderBy(entity => entity.Games.Count).ThenBy(entity => entity.Name),
            _ => isDescending
                ? query.OrderByDescending(entity => entity.Name)
                : query.OrderBy(entity => entity.Name)
        };
    }
}
