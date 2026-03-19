using GameLauncher.BL.Models;
using GameLauncher.DAL.Entities;

namespace GameLauncher.BL.Mappers;

public class UserMapper
{
    public UserListModel MapToListModel(UserEntity entity)
    {
        return new UserListModel
        {
            Id = entity.Id,
            Username = entity.Username,
            Email = entity.Email,
            FirstName = entity.FirstName,
            LastName = entity.LastName
        };
    }

    public UserDetailModel MapToDetailModel(UserEntity entity, LibraryMapper libraryMapper)
    {
        return new UserDetailModel
        {
            Id = entity.Id,
            Username = entity.Username,
            Email = entity.Email,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            Libraries = entity.Libraries
                .Select(l => libraryMapper.MapToDetailModel(l))
                .ToList()
        };
    }
}