using GameLauncher.DAL.Entities;
using GameLauncher.DAL.Repositories;
using GameLauncher.BL.Models;
using GameLauncher.BL.Mappers;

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
    {
        return _repository.Get()
            .Select(entity => _mapper.MapToListModel(entity))
            .ToList();
    }

    public GameTitleDetailModel? GetGameDetail(Guid id)
    {
        var entity = _repository.Get().FirstOrDefault(e => e.Id == id);
        return entity == null ? null : _mapper.MapToDetailModel(entity);
    }
}