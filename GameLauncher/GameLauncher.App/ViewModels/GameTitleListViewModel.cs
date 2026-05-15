using CommunityToolkit.Mvvm.ComponentModel;
using GameLauncher.BL.Facades;

namespace GameLauncher.App.ViewModels;

public partial class GameTitleListViewModel : ObservableObject
{
    private readonly GameTitleFacade _facade;

    public GameTitleListViewModel(GameTitleFacade facade)
    {
        _facade = facade;
    }
}