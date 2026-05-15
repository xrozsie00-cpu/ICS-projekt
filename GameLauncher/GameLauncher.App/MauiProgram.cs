using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using GameLauncher.DAL;
using GameLauncher.DAL.Repositories;
using GameLauncher.BL.Facades;
using GameLauncher.App.ViewModels;

namespace GameLauncher.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif
        
        // 1. DAL Layer - DbContext and Factory
        // Registers the factory for creating database contexts with a local SQLite file.
        builder.Services.AddSingleton<IDbContextFactory<GameLauncherDbContext>>(
            new GameLauncherDbContextFactory());

        // 2. DAL Layer - Repositories
        // Registered as Transient because they are lightweight and should be created per request.
        builder.Services.AddTransient<GameTitleRepository>();
        builder.Services.AddTransient<LibraryRepository>();
        builder.Services.AddTransient<UserRepository>();
        builder.Services.AddTransient<StudioRepository>();

        // 3. BL Layer - Facades
        // ViewModels will request these through their constructors.
        builder.Services.AddTransient<GameTitleFacade>();
        builder.Services.AddTransient<LibraryFacade>();
        builder.Services.AddTransient<UserFacade>();
        builder.Services.AddTransient<StudioFacade>();

        // 4. App Layer - ViewModels (Task 25)
        // Registering both List and Detail ViewModels for each entity.
        builder.Services.AddTransient<GameTitleListViewModel>();
        builder.Services.AddTransient<GameTitleDetailViewModel>();
        builder.Services.AddTransient<LibraryListViewModel>();
        builder.Services.AddTransient<LibraryDetailViewModel>();
        builder.Services.AddTransient<UserListViewModel>();
        builder.Services.AddTransient<UserDetailViewModel>();

        return builder.Build();
    }
}