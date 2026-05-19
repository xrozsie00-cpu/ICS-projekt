using GameLauncher.App.Shells;
using GameLauncher.App.Views;
using Microsoft.Extensions.DependencyInjection;

namespace GameLauncher.App;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new Shells.AppShell());
    }
}