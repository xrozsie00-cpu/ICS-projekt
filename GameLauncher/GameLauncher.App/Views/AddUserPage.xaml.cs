using System;
using Microsoft.Maui.Controls;

namespace GameLauncher.App.Views;

public partial class AddUserPage : ContentPage
{
    public AddUserPage()
    {
        InitializeComponent();
    }

    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        // Close the page
        await Shell.Current.GoToAsync("..");
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        // TODO: Save user via BL/facade. For now just go back.
        await Shell.Current.GoToAsync("..");
    }

    private async void OnBackTapped(object? sender, Microsoft.Maui.Controls.TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}



