using CommunityToolkit.Mvvm.ComponentModel;
using GameLauncher.BL.Facades;

namespace GameLauncher.App.ViewModels;

public partial class GameTitleDetailViewModel : ObservableObject
{
    private readonly GameTitleFacade _facade;

    public GameTitleDetailViewModel(GameTitleFacade facade)
    {
        _facade = facade;
    }
}