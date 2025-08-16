using Arbresoft.Homebox.Client.Application;
using Arbresoft.Homebox.Client.Domain.Interfaces;
using Arbresoft.Homebox.Client.Domain.Repositories;
using Arbresoft.Homebox.Client.Infrastructure;
using Arbresoft.Homebox.Client.Infrastructure.ApiClients;
using Arbresoft.Homebox.Client.Infrastructure.Providers;
using Arbresoft.Homebox.Client.Infrastructure.Repositories;
using Arbresoft.Homebox.Client.Presentation.Pages;
using Arbresoft.Homebox.Client.Presentation.Popups;
using Arbresoft.Homebox.Client.Presentation.Toolkit;
using Arbresoft.Homebox.Client.Presentation.ViewModels;
using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Core;
using Microsoft.EntityFrameworkCore;

namespace Arbresoft.Homebox.Client.Presentation;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiCommunityToolkit()
            // .UseMauiCommunityToolkitCore()
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddMediator();
        builder.Services.AddDbContext<AppDbContext>();
        builder.Services.AddTransient<IUnitOfWork, UnitOfWork>();
        builder.Services.AddSingleton<ITokenProvider, TokenProvider>();
        builder.Services.AddSingleton<IApiClient, ApiClient>();
        builder.Services.AddTransient<SettingsViewModel>();
        builder.Services.AddTransient<SettingsPage>();
        builder.Services.AddTransient<LocationsPageViewModel>();
        builder.Services.AddTransient<LocationsPage>();
        builder.Services.AddTransient<AddLocationPageViewModel>();
        builder.Services.AddTransient<AddLocationPage>();
        builder.Services.AddTransient<AddItemPage>();
        builder.Services.AddTransient<AddItemPageViewModel>();
        builder.Services.AddTransientPopup<LocationPopup, LocationPopupViewModel>();
        
        builder.Services.BuildServiceProvider()
            .GetRequiredService<AppDbContext>()
            .Database
            .Migrate();
        
        var popupService = builder.Services.BuildServiceProvider()
            .GetRequiredService<IPopupService>();
        
        PopupServiceProvider.Instance.SetPopupService(popupService);

        return builder.Build();
    }
}