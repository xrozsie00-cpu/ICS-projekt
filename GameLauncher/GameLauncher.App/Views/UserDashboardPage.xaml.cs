namespace GameLauncher.App.Views;

[QueryProperty(nameof(UserName), "userName")]
public partial class UserDashboardPage : ContentPage
{
    private string _userName = "User";

    public string UserName
    {
        get => _userName;
        set
        {
            _userName = value;
            UserNameLabel.Text = _userName;
        }
    }

    public UserDashboardPage()
    {
        InitializeComponent();
        UserNameLabel.Text = _userName;
    }

    private async void OnBackTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnLibraryTapped(object? sender, TappedEventArgs e)
    {
        var libraryName = e.Parameter?.ToString() ?? "Library";
        var route = $"library-dashboard?libraryName={Uri.EscapeDataString(libraryName)}";
        await Shell.Current.GoToAsync(route);
    }

    private void OnAddLibraryTapped(object? sender, TappedEventArgs e)
    {
        // Show modal overlay
        AddLibraryOverlay!.IsVisible = true;
    }

    private void OnAddLibraryCloseTapped(object? sender, TappedEventArgs e)
    {
        // Close modal overlay
        AddLibraryOverlay!.IsVisible = false;
    }

    private void OnAddLibraryOverlayTapped(object? sender, TappedEventArgs e)
    {
        // Click outside modal: close
        AddLibraryOverlay!.IsVisible = false;
    }

    private void OnAddLibraryConfirmClicked(object? sender, EventArgs e)
    {
        var name = NewLibraryNameEntry?.Text?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            // simple feedback: could show a toast or label; for now, just return
            return;
        }

        // TODO: call BL/facade to add library. For now just close modal.
        AddLibraryOverlay!.IsVisible = false;
        if (NewLibraryNameEntry != null)
            NewLibraryNameEntry.Text = string.Empty;
    }

    private async void OnEditTapped(object? sender, TappedEventArgs e)
    {
        var route = $"edit-user?mode=edit&userName={Uri.EscapeDataString(UserName)}";
        await Shell.Current.GoToAsync(route);
    }
}
