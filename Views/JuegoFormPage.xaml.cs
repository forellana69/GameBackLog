using GameBacklog.ViewModels;

namespace GameBacklog.Views;

public partial class JuegoFormPage : ContentPage
{
    private readonly JuegoFormViewModel _vm;

    public JuegoFormPage(JuegoFormViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.CargarAsync(); // Carga los Picker y, si es edición, el videojuego
    }
}
