namespace GameLauncher.App.Views;

public partial class UserSelectionPage : ContentPage
{
    public UserSelectionPage()
    {
        InitializeComponent();
    }

    private async void OnUserCardTapped(object? sender, TappedEventArgs e)
    {
        var displayName = e.Parameter?.ToString() ?? "User";
        var route = $"user-dashboard?userName={Uri.EscapeDataString(displayName)}";
        await Shell.Current.GoToAsync(route);
    }
}
