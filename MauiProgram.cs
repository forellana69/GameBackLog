using Microsoft.Extensions.Logging;
using GameBacklog.Services;
using GameBacklog.ViewModels;
using GameBacklog.Views;

namespace GameBacklog;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        builder.Services.AddSingleton<DatabaseService>();

        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<BibliotecaViewModel>();
        builder.Services.AddTransient<JuegoFormViewModel>();
        builder.Services.AddTransient<DetalleJuegoViewModel>();

        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<BibliotecaPage>();
        builder.Services.AddTransient<JuegoFormPage>();
        builder.Services.AddTransient<DetalleJuegoPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
