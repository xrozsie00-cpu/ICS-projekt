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
}
