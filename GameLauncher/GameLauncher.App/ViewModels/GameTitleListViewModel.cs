using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameLauncher.BL.Facades;
using GameLauncher.BL.Models;
using GameLauncher.BL.Models.QueryModels;

namespace GameLauncher.App.ViewModels;

public partial class GameTitleListViewModel : ObservableObject
{
    private readonly GameTitleFacade _facade;

    //properties for data binding 
    [ObservableProperty]
    //add game -> UI will rewrite automatically 
    private ObservableCollection<GameTitleListModel> _games = new();

    [ObservableProperty]
    private string? _searchText;

    [ObservableProperty]
    private bool _isLoading;

    public GameTitleListViewModel(GameTitleFacade facade)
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
            var query = new GameTitleListQueryModel
            {
                SearchText = SearchText
                // TODO: filters by genre, studio etc. - wait on UI
            };
            
            var result = _facade.GetGameList(query);

            Games.Clear();
            foreach (var game in result)
            {
                Games.Add(game);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }
}