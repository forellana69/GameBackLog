using System.Windows.Input;
using GameBacklog.Models;
using GameBacklog.Services;
using GameBacklog.Views;

namespace GameBacklog.ViewModels;

public class DashboardViewModel : BaseViewModel
{
    private readonly DatabaseService _dbService;
    private int _total;
    private int _pendientes;
    private int _jugando;
    private int _terminados;
    private int _abandonados;

    public int Total
    {
        get => _total;
        set => SetProperty(ref _total, value);
    }

    public int Pendientes
    {
        get => _pendientes;
        set => SetProperty(ref _pendientes, value);
    }

    public int Jugando
    {
        get => _jugando;
        set => SetProperty(ref _jugando, value);
    }

    public int Terminados
    {
        get => _terminados;
        set => SetProperty(ref _terminados, value);
    }

    public int Abandonados
    {
        get => _abandonados;
        set => SetProperty(ref _abandonados, value);
    }

    public ICommand IrABibliotecaCommand { get; }
    public ICommand NuevoJuegoCommand { get; }

    public DashboardViewModel(DatabaseService dbService)
    {
        _dbService = dbService;
        IrABibliotecaCommand = new Command(async () => await Shell.Current.GoToAsync("//BibliotecaPage"));
        NuevoJuegoCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(JuegoFormPage)));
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
            var juegos = await _dbService.ObtenerJuegosAsync();

            Total = juegos.Count;
            Pendientes = juegos.Count(j => j.Estado == Juego.Pendiente);
            Jugando = juegos.Count(j => j.Estado == Juego.Jugando);
            Terminados = juegos.Count(j => j.Estado == Juego.Terminado);
            Abandonados = juegos.Count(j => j.Estado == Juego.Abandonado);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Error al cargar el resumen: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
