namespace GameLauncher.App.Views;

[QueryProperty(nameof(LibraryName), "libraryName")]
public partial class LibraryDashboardPage : ContentPage
{
    private bool _isSortMenuOpen;
    private string _libraryName = "Library";

    public string LibraryName
    {
        get => _libraryName;
        set
        {
            _libraryName = value;
            LibraryNameLabel.Text = _libraryName;
        }
    }

    public LibraryDashboardPage()
    {
        InitializeComponent();
        LibraryNameLabel.Text = _libraryName;
        SortMenu.IsVisible = false;
        SortMenuOverlay.IsVisible = false;
    }

    private async void OnBackTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void OnSortTapped(object? sender, TappedEventArgs e)
    {
        _isSortMenuOpen = !_isSortMenuOpen;
        SortMenu.IsVisible = _isSortMenuOpen;
        SortMenuOverlay.IsVisible = _isSortMenuOpen;
    }

    private void OnSortOverlayTapped(object? sender, TappedEventArgs e)
    {
        _isSortMenuOpen = false;
        SortMenu.IsVisible = false;
        SortMenuOverlay.IsVisible = false;
    }

    private void OnSortOptionTapped(object? sender, TappedEventArgs e)
    {
        var selected = e.Parameter?.ToString();
        if (!string.IsNullOrWhiteSpace(selected))
        {
            SortLabel.Text = selected;
        }

        _isSortMenuOpen = false;
        SortMenu.IsVisible = false;
        SortMenuOverlay.IsVisible = false;
    }

    private void OnGameTapped(object? sender, TappedEventArgs e)
    {
        var raw = e.Parameter?.ToString();
        if (string.IsNullOrWhiteSpace(raw))
        {
            return;
        }

        var parts = raw.Split('|');
        if (parts.Length >= 3)
        {
            StudioNameValue.Text = parts[0].Trim();
            StudioCountryValue.Text = parts[1].Trim();
            StudioDescriptionValue.Text = parts[2].Trim();
        }
    }
}
