using System;
using Microsoft.Maui.Controls;

namespace GameLauncher.App.Views;

public partial class AddUserPage : ContentPage, Microsoft.Maui.Controls.IQueryAttributable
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

    // Support being opened in add or edit mode via Shell query parameters
    private string? _mode;
    private string? _userNameParam;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("mode", out var m))
            _mode = m?.ToString();
        if (query.TryGetValue("userName", out var u))
            _userNameParam = u?.ToString();

        UpdateViewForMode();
    }

    private void UpdateViewForMode()
    {
        // If editing, adjust headings and prefill fields (simple behavior for now)
        if (_mode == "edit")
        {
            if (this.FindByName<Label>("HeaderLabel") is Label header)
                header.Text = "EDIT USER";
            if (this.FindByName<Label>("SaveLabel") is Label saveLabel)
                saveLabel.Text = "SAVE CHANGES";
            if (!string.IsNullOrEmpty(_userNameParam))
            {
                var decoded = Uri.UnescapeDataString(_userNameParam!);
                if (this.FindByName<Label>("SubHeaderLabel") is Label sub)
                    sub.Text = decoded;
                if (this.FindByName<Entry>("UsernameEntry") is Entry uname)
                    uname.Text = decoded;
                // TODO: load other user details from BL when available
            }
        }
        else
        {
            if (this.FindByName<Label>("HeaderLabel") is Label header)
                header.Text = "ADD USER";
            if (this.FindByName<Label>("SaveLabel") is Label saveLabel)
                saveLabel.Text = "CREATE USER";
            if (this.FindByName<Label>("SubHeaderLabel") is Label sub)
                sub.Text = "create new user";
        }
    }

    private async void OnSaveTapped(object? sender, Microsoft.Maui.Controls.TappedEventArgs e)
    {
        // Delegate to existing save handler
        await SaveAndCloseAsync();
    }

    private async System.Threading.Tasks.Task SaveAndCloseAsync()
    {
        // TODO: Save user via BL/facade. For now just go back.
        await Shell.Current.GoToAsync("..");
    }
}



