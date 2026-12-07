using GameBacklog.ViewModels;

namespace GameBacklog.Views;

public partial class DetalleJuegoPage : ContentPage
{
    private readonly DetalleJuegoViewModel _vm;

    public DetalleJuegoPage(DetalleJuegoViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.CargarAsync(); // Recarga el juego y sus sesiones (también al volver de editar)
    }
}
