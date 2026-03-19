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
            FirstName = entity.FirstName,
            LastName = entity.LastName
        };
    }
}