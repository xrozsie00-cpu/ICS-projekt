using GameLauncher.DAL.Entities;
using GameLauncher.DAL.Repositories;
using GameLauncher.BL.Models;
using GameLauncher.BL.Mappers;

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

    // Získání kolekce všech uživatelů ve formátu pro seznamy
    public List<UserListModel> GetUserList()
    {
        return _repository.Get()
            .Select(entity => _mapper.MapToListModel(entity))
            .ToList();
    }

    // Získání detailu konkrétního uživatele podle ID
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
}
