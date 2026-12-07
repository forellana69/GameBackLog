using GameBacklog.ViewModels;

namespace GameBacklog.Views;

public partial class BibliotecaPage : ContentPage
{
    private readonly BibliotecaViewModel _vm;

    public BibliotecaPage(BibliotecaViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.CargarAsync(); // Recarga la lista al mostrar la página
    }
}
