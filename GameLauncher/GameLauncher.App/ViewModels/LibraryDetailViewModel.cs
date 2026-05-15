using CommunityToolkit.Mvvm.ComponentModel;
using GameLauncher.BL.Facades;

namespace GameLauncher.App.ViewModels;

public partial class LibraryDetailViewModel : ObservableObject
{
    private readonly LibraryFacade _facade;

    public LibraryDetailViewModel(LibraryFacade facade)
    {
        _facade = facade;
    }
}