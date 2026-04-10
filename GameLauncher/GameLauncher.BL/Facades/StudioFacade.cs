using GameLauncher.DAL.Entities;
using GameLauncher.DAL.Repositories;
using GameLauncher.BL.Models;
using GameLauncher.BL.Mappers;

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

    // Získání kolekce všech studií ve formátu pro seznamy
    public List<StudioListModel> GetStudioList()
    {
        return _repository.Get()
            .Select(entity => _mapper.MapToListModel(entity))
            .ToList();
    }

    // Získání detailu konkrétního studia podle ID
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
}
