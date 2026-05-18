using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameLauncher.BL.Facades;
using GameLauncher.BL.Models;

namespace GameLauncher.App.ViewModels;

[QueryProperty(nameof(Id), "id")]
public partial class GameTitleDetailViewModel : ObservableObject
{
    private readonly GameTitleFacade _facade;

    //properties for data binding 
    [ObservableProperty]
    private Guid _id;

    [ObservableProperty]
    private GameTitleDetailModel? _game;

    [ObservableProperty]
    private bool _isLoading;

    public GameTitleDetailViewModel(GameTitleFacade facade)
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
            Game = _facade.GetGameDetail(Id);
        }
        finally
        {
            IsLoading = false;
        }
    }
}