using GameLauncher.DAL.Entities;
using GameLauncher.DAL.Repositories;
using GameLauncher.BL.Models;
using GameLauncher.BL.Mappers;
using GameLauncher.BL.Models.QueryModels;
using Microsoft.EntityFrameworkCore;

namespace GameLauncher.BL.Facades;

public class UserFacade
{
    private readonly IRepository<UserEntity> _repository;
    private readonly UserMapper _mapper;

    public UserFacade(IRepository<UserEntity> repository, UserMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public List<UserListModel> GetUserList()
        => GetUserList(new UserListQueryModel());

    public List<UserListModel> GetUserList(UserListQueryModel queryModel)
    {
        var query = _repository.Get();

        if (!string.IsNullOrWhiteSpace(queryModel.SearchText))
        {
            var pattern = $"%{queryModel.SearchText.Trim()}%";
            query = query.Where(entity =>
                EF.Functions.Like(entity.Username, pattern) ||
                EF.Functions.Like(entity.Email, pattern) ||
                (entity.FirstName != null && EF.Functions.Like(entity.FirstName, pattern)) ||
                (entity.LastName != null && EF.Functions.Like(entity.LastName, pattern)));
        }

        if (!string.IsNullOrWhiteSpace(queryModel.EmailDomain))
        {
            var normalizedDomain = queryModel.EmailDomain.Trim().TrimStart('@');
            query = query.Where(entity => EF.Functions.Like(entity.Email, $"%@{normalizedDomain}"));
        }

        query = ApplySorting(query, queryModel);

        return query
            .Select(entity => new UserListModel
            {
                Id = entity.Id,
                Username = entity.Username
            })
            .ToList();
    }

    public UserDetailModel? GetUserDetail(Guid id)
    {
        var entity = _repository.Get().FirstOrDefault(e => e.Id == id);
        return entity == null ? null : _mapper.MapToDetailModel(entity);
    }

    public UserDetailModel Create(UserDetailModel model)
    {
        var entity = _mapper.MapToEntity(model);
        _repository.Insert(entity);
        return GetUserDetail(entity.Id)!;
    }

    public UserDetailModel Update(UserDetailModel model)
    {
        var entity = _mapper.MapToEntity(model);
        _repository.Update(entity);
        return GetUserDetail(entity.Id)!;
    }

    public void Delete(Guid id)
    {
        _repository.Delete(id);
    }

    private static IQueryable<UserEntity> ApplySorting(
        IQueryable<UserEntity> query,
        UserListQueryModel queryModel)
    {
        var sortBy = string.IsNullOrWhiteSpace(queryModel.SortBy)
            ? "username"
            : queryModel.SortBy.Trim().ToLowerInvariant();
        var isDescending = queryModel.SortDirection == SortDirection.Descending;

        return sortBy switch
        {
            "firstname" => isDescending
                ? query.OrderByDescending(entity => entity.FirstName).ThenBy(entity => entity.Username)
                : query.OrderBy(entity => entity.FirstName).ThenBy(entity => entity.Username),
            "lastname" => isDescending
                ? query.OrderByDescending(entity => entity.LastName).ThenBy(entity => entity.Username)
                : query.OrderBy(entity => entity.LastName).ThenBy(entity => entity.Username),
            "email" => isDescending
                ? query.OrderByDescending(entity => entity.Email).ThenBy(entity => entity.Username)
                : query.OrderBy(entity => entity.Email).ThenBy(entity => entity.Username),
            "librariescount" => isDescending
                ? query.OrderByDescending(entity => entity.Libraries.Count).ThenBy(entity => entity.Username)
                : query.OrderBy(entity => entity.Libraries.Count).ThenBy(entity => entity.Username),
            _ => isDescending
                ? query.OrderByDescending(entity => entity.Username)
                : query.OrderBy(entity => entity.Username)
        };
    }
}
