using GameLauncher.App.Views;

namespace GameLauncher.App.Shells;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("user-dashboard", typeof(UserDashboardPage));
        Routing.RegisterRoute("library-dashboard", typeof(LibraryDashboardPage));
        Routing.RegisterRoute("add-user", typeof(GameLauncher.App.Views.AddUserPage));
        Routing.RegisterRoute("edit-user", typeof(GameLauncher.App.Views.AddUserPage));
    }
}
