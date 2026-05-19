using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameLauncher.BL.Facades;
using GameLauncher.BL.Models;
using System.Collections.ObjectModel;
using System.Linq;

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
    
    
    
    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _currentSortOption = "SORT BY";

    [ObservableProperty]
    private bool _isSortMenuVisible;

    
    
    [ObservableProperty]
    private bool _isAddGameOverlayVisible;

    [ObservableProperty]
    private string _newGameName = string.Empty;
    
    public ObservableCollection<GameTitleListModel> Games { get; } = new();
    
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
            Library = _facade.GetLibraryDetail(Id, SearchText, CurrentSortOption);
            Games.Clear();

            if (Library is null)
                return;

            foreach (var game in Library.Games)
            {
                Games.Add(game);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }
    
    partial void OnSearchTextChanged(string value) => LoadData();
    partial void OnCurrentSortOptionChanged(string value) => LoadData();

    
    
    [RelayCommand]
    public void ToggleSortMenu()
    {
        IsSortMenuVisible = !IsSortMenuVisible;
    }

    [RelayCommand]
    public void SelectSortOption(string option)
    {
        CurrentSortOption = option;
        IsSortMenuVisible = false;
    }

    [RelayCommand]
    public void ToggleAddGameOverlay()
    {
        IsAddGameOverlayVisible = !IsAddGameOverlayVisible;
        if (!IsAddGameOverlayVisible)
        {
            NewGameName = string.Empty; 
        }
    }

    [RelayCommand]
    public void AddGameConfirm()
    {
        if (string.IsNullOrWhiteSpace(NewGameName)) 
            return;
        
        // TODO: connect facade for storing in DB

        ToggleAddGameOverlay(); 
        LoadData();             
    }
}