using System.Collections.ObjectModel;
using System.Windows.Input;
using GameBacklog.Models;
using GameBacklog.Services;
using GameBacklog.Views;

namespace GameBacklog.ViewModels;

public class BibliotecaViewModel : BaseViewModel
{
    private const string Todos = "Todos";

    private readonly DatabaseService _dbService;
    private List<Juego> _todos = new();
    private string _textoBusqueda = string.Empty;
    private string _estadoFiltro = Todos;

    public ObservableCollection<Juego> Juegos { get; } = new();

    public List<string> OpcionesFiltro { get; } = new()
    {
        Todos, Juego.Pendiente, Juego.Jugando, Juego.Terminado, Juego.Abandonado
    };

    public string TextoBusqueda
    {
        get => _textoBusqueda;
        set
        {
            if (SetProperty(ref _textoBusqueda, value ?? string.Empty))
            {
                AplicarFiltros();
            }
        }
    }

    public string EstadoFiltro
    {
        get => _estadoFiltro;
        set
        {
            if (SetProperty(ref _estadoFiltro, value ?? Todos))
            {
                AplicarFiltros();
            }
        }
    }

    public ICommand NuevoJuegoCommand { get; }
    public ICommand VerDetalleCommand { get; }

    public BibliotecaViewModel(DatabaseService dbService)
    {
        _dbService = dbService;
        NuevoJuegoCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(JuegoFormPage)));
        VerDetalleCommand = new Command<Juego>(async (j) => await VerDetalleAsync(j));
    }

    public async Task CargarAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        try
        {
            _todos = await _dbService.ObtenerJuegosAsync();
            AplicarFiltros();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Error al cargar la biblioteca: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void AplicarFiltros()
    {
        string texto = TextoBusqueda.Trim();

        var resultado = _todos.Where(j => j.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase));

        if (EstadoFiltro != Todos)
        {
            resultado = resultado.Where(j => j.Estado == EstadoFiltro);
        }

        Juegos.Clear();

        foreach (var juego in resultado)
        {
            Juegos.Add(juego);
        }
    }

    private async Task VerDetalleAsync(Juego juego)
    {
        if (juego == null)
        {
            return;
        }

        await Shell.Current.GoToAsync($"{nameof(DetalleJuegoPage)}?id={juego.IdJuego}");
    }
}
