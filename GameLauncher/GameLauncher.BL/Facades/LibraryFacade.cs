using GameLauncher.DAL.Entities;
using GameLauncher.DAL.Repositories;
using GameLauncher.BL.Models;
using GameLauncher.BL.Mappers;
using GameLauncher.BL.Models.QueryModels;
using Microsoft.EntityFrameworkCore;

namespace GameLauncher.BL.Facades;

public class LibraryFacade
{
    private readonly IRepository<LibraryEntity> _repository;
    private readonly LibraryMapper _mapper;

    public LibraryFacade(IRepository<LibraryEntity> repository, LibraryMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public List<LibraryListModel> GetLibraryList()
        => GetLibraryList(new LibraryListQueryModel());

    public List<LibraryListModel> GetLibraryList(LibraryListQueryModel queryModel)
    {
        var query = _repository.Get();

        if (!string.IsNullOrWhiteSpace(queryModel.SearchText))
        {
            var pattern = $"%{queryModel.SearchText.Trim()}%";
            query = query.Where(entity =>
                EF.Functions.Like(entity.Name, pattern) ||
                (entity.Owner != null && EF.Functions.Like(entity.Owner.Username, pattern)));
        }

        if (!string.IsNullOrWhiteSpace(queryModel.Name))
        {
            var pattern = $"%{queryModel.Name.Trim()}%";
            query = query.Where(entity => EF.Functions.Like(entity.Name, pattern));
        }

        if (!string.IsNullOrWhiteSpace(queryModel.OwnerUsername))
        {
            var pattern = $"%{queryModel.OwnerUsername.Trim()}%";
            query = query.Where(entity => entity.Owner != null && EF.Functions.Like(entity.Owner.Username, pattern));
        }

        if (queryModel.UserId.HasValue)
        {
            query = query.Where(entity => entity.UserId == queryModel.UserId.Value);
        }

        if (queryModel.GameTitleId.HasValue)
        {
            query = query.Where(entity => entity.LibraryGameTitles.Any(link => link.GameTitleId == queryModel.GameTitleId.Value));
        }

        if (queryModel.MinGamesCount.HasValue)
        {
            query = query.Where(entity => entity.LibraryGameTitles.Count >= queryModel.MinGamesCount.Value);
        }

        if (queryModel.MaxGamesCount.HasValue)
        {
            query = query.Where(entity => entity.LibraryGameTitles.Count <= queryModel.MaxGamesCount.Value);
        }

        query = ApplySorting(query, queryModel);

        return query
            .Select(entity => new LibraryListModel
            {
                Id = entity.Id,
                Name = entity.Name
            })
            .ToList();
    }

    public LibraryDetailModel? GetLibraryDetail(Guid id)
    {
        var entity = _repository.Get().FirstOrDefault(e => e.Id == id);
        return entity == null ? null : _mapper.MapToDetailModel(entity);
    }

    public LibraryDetailModel Create(LibraryDetailModel model)
    {
        var entity = _mapper.MapToEntity(model);
        _repository.Insert(entity);
        return GetLibraryDetail(entity.Id)!;
    }

    public LibraryDetailModel Update(LibraryDetailModel model)
    {
        var entity = _mapper.MapToEntity(model);
        _repository.Update(entity);
        return GetLibraryDetail(entity.Id)!;
    }

    public void Delete(Guid id)
    {
        _repository.Delete(id);
    }

    private static IQueryable<LibraryEntity> ApplySorting(
        IQueryable<LibraryEntity> query,
        LibraryListQueryModel queryModel)
    {
        var sortBy = string.IsNullOrWhiteSpace(queryModel.SortBy)
            ? "name"
            : queryModel.SortBy.Trim().ToLowerInvariant();
        var isDescending = queryModel.SortDirection == SortDirection.Descending;

        return sortBy switch
        {
            "owner" or "username" or "ownerusername" => isDescending
                ? query.OrderByDescending(entity => entity.Owner != null ? entity.Owner.Username : null).ThenBy(entity => entity.Name)
                : query.OrderBy(entity => entity.Owner != null ? entity.Owner.Username : null).ThenBy(entity => entity.Name),
            "games" or "gamescount" => isDescending
                ? query.OrderByDescending(entity => entity.LibraryGameTitles.Count).ThenBy(entity => entity.Name)
                : query.OrderBy(entity => entity.LibraryGameTitles.Count).ThenBy(entity => entity.Name),
            _ => isDescending
                ? query.OrderByDescending(entity => entity.Name)
                : query.OrderBy(entity => entity.Name)
        };
    }
}
