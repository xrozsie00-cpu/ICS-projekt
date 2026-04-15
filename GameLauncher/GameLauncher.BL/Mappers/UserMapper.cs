using GameLauncher.DAL.Entities;
using GameLauncher.BL.Models;
using System.Linq;

namespace GameLauncher.BL.Mappers;

public class UserMapper
{
    private readonly LibraryMapper _libraryMapper = new();

    public UserEntity MapToEntity(UserDetailModel model)
    {
        return new UserEntity
        {
            Id = model.Id == Guid.Empty ? Guid.NewGuid() : model.Id,
            FirstName = model.FirstName,
            LastName = model.LastName,
            Username = model.Username,
            Email = model.Email
        };
    }

    public UserListModel MapToListModel(UserEntity entity)
    {
        return new UserListModel
        {
            Id = entity.Id,
            Username = entity.Username
        };
    }

    public UserDetailModel MapToDetailModel(UserEntity entity)
    {
        return new UserDetailModel
        {
            Id = entity.Id,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            Username = entity.Username,
            Email = entity.Email,
            Libraries = entity.Libraries.Select(l => _libraryMapper.MapToListModel(l)).ToList()
        };
    }
}
