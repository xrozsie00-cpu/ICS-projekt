using GameLauncher.DAL.Entities;
using GameLauncher.DAL.Repositories;
using GameLauncher.BL.Models;
using GameLauncher.BL.Mappers;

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

    // Získání kolekce všech knihoven ve formátu pro seznamy
    public List<LibraryListModel> GetLibraryList()
    {
        return _repository.Get()
            .Select(entity => _mapper.MapToListModel(entity))
            .ToList();
    }

    // Získání detailu konkrétní knihovny podle ID
    public LibraryDetailModel? GetLibraryDetail(Guid id)
    {
        var entity = _repository.Get().FirstOrDefault(e => e.Id == id);
        return entity == null ? null : _mapper.MapToDetailModel(entity);
    }
}