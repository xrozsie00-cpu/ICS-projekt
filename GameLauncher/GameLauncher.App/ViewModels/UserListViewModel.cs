using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameLauncher.BL.Facades;
using GameLauncher.BL.Models;
using GameLauncher.BL.Models.QueryModels;

namespace GameLauncher.App.ViewModels;

public partial class UserListViewModel : ObservableObject
{
    private readonly UserFacade _facade;

    [ObservableProperty]
    private ObservableCollection<UserListModel> _users = new();

    [ObservableProperty]
    private string? _searchText;

    [ObservableProperty]
    private bool _isLoading;

    public UserListViewModel(UserFacade facade)
    {
        _facade = facade;
    }

    [RelayCommand]
    public void LoadData()
    {
        IsLoading = true;

        try
        {
            var query = new UserListQueryModel
            {
                SearchText = SearchText
                // TODO: filters by genre, studio etc. - wait on UI
            };

            var result = _facade.GetUserList(query);

            Users.Clear();
            foreach (var user in result)
            {
                Users.Add(user);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }
}