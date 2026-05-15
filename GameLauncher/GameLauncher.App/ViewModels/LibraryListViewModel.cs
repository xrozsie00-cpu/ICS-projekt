using CommunityToolkit.Mvvm.ComponentModel;
using GameLauncher.BL.Facades;

namespace GameLauncher.App.ViewModels;

public partial class LibraryListViewModel : ObservableObject
{
    private readonly LibraryFacade _facade;

    public LibraryListViewModel(LibraryFacade facade)
    {
        _facade = facade;
    }
}