namespace GameBacklog;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Tema oscuro fijo para toda la aplicación
        UserAppTheme = AppTheme.Dark;
    }

    // Forma actual de definir la ventana inicial (reemplaza a MainPage = new AppShell())
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
