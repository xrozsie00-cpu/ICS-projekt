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
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("NoBorder", (handler, view) =>
        {
#if MACCATALYST || IOS
    handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
#elif ANDROID
    handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#elif WINDOWS
    handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
#endif
        });
        
        //DAL Layer - registers factory for creating db contexts 
        builder.Services.AddSingleton<IDbContextFactory<GameLauncherDbContext>>(
            new GameLauncherDbContextFactory());
        
        //DAL layer - registered as Transient bcs should be created per request
        builder.Services.AddTransient<GameTitleRepository>();
        builder.Services.AddTransient<LibraryRepository>();
        builder.Services.AddTransient<UserRepository>();
        builder.Services.AddTransient<StudioRepository>();
        
        //BL layer - ViewModel will request through their constructors
        builder.Services.AddTransient<GameTitleFacade>();
        builder.Services.AddTransient<LibraryFacade>();
        builder.Services.AddTransient<UserFacade>();
        builder.Services.AddTransient<StudioFacade>();
        
        //App Layer - registering List + Detail VM for each entity
        builder.Services.AddTransient<GameTitleListViewModel>();
        builder.Services.AddTransient<GameTitleDetailViewModel>();
        builder.Services.AddTransient<LibraryListViewModel>();
        builder.Services.AddTransient<LibraryDetailViewModel>();
        builder.Services.AddTransient<UserListViewModel>();
        builder.Services.AddTransient<UserDetailViewModel>();

        return builder.Build();
    }
}