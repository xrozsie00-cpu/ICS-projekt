using CommunityToolkit.Mvvm.ComponentModel;
using GameLauncher.BL.Facades;

namespace GameLauncher.App.ViewModels;

public partial class UserDetailViewModel : ObservableObject
{
    private readonly UserFacade _facade;

    public UserDetailViewModel(UserFacade facade)
    {
        _facade = facade;
    }
}