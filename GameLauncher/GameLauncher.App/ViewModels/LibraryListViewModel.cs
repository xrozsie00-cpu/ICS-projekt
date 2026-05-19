using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameLauncher.BL.Facades;
using GameLauncher.BL.Models;
using GameLauncher.BL.Models.QueryModels;

namespace GameLauncher.App.ViewModels;

public partial class LibraryListViewModel : ObservableObject
{
    private readonly LibraryFacade _facade;

    [ObservableProperty]
    private ObservableCollection<LibraryListModel> _libraries = new();

    [ObservableProperty]
    private string? _searchText;

    [ObservableProperty]
    private bool _isLoading;

    public LibraryListViewModel(LibraryFacade facade)
    {
        _facade = facade;
    }

    //commands for data binding 
    [RelayCommand]
    public void LoadData()
    {
        IsLoading = true;

        try
        {
            var query = new LibraryListQueryModel
            {
                SearchText = SearchText
                // TODO: filters by genre, studio etc. - wait on UI
            };

            var result = _facade.GetLibraryList(query);

            Libraries.Clear();
            foreach (var library in result)
            {
                Libraries.Add(library);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }
}