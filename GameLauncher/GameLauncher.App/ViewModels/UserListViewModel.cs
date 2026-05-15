using CommunityToolkit.Mvvm.ComponentModel;
using GameLauncher.BL.Facades;

namespace GameLauncher.App.ViewModels;

public partial class UserListViewModel : ObservableObject
{
    private readonly UserFacade _facade;

    public UserListViewModel(UserFacade facade)
    {
        _facade = facade;
    }
}