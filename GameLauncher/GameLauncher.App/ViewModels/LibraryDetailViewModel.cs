using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameLauncher.BL.Facades;
using GameLauncher.BL.Models;

namespace GameLauncher.App.ViewModels;

[QueryProperty(nameof(Id), "id")]
public partial class LibraryDetailViewModel : ObservableObject
{
    private readonly LibraryFacade _facade;

    //properties for data binding
    [ObservableProperty]
    private Guid _id;

    [ObservableProperty]
    private LibraryDetailModel? _library;

    [ObservableProperty]
    private bool _isLoading;

    public LibraryDetailViewModel(LibraryFacade facade)
    {
        _facade = facade;
    }

    //commands for data binding 
    [RelayCommand]
    public void LoadData()
    {
        if (Id == Guid.Empty)
            return;

        IsLoading = true;

        try
        {
            Library = _facade.GetLibraryDetail(Id);
        }
        finally
        {
            IsLoading = false;
        }
    }
}