using GameBacklog.Views;

namespace GameBacklog;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Rutas de las páginas a las que se navega con GoToAsync
        Routing.RegisterRoute(nameof(JuegoFormPage), typeof(JuegoFormPage));
        Routing.RegisterRoute(nameof(DetalleJuegoPage), typeof(DetalleJuegoPage));
    }
}
