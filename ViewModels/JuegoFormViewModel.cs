using System.Collections.ObjectModel;
using System.Windows.Input;
using GameBacklog.Models;
using GameBacklog.Services;

namespace GameBacklog.ViewModels;

[QueryProperty(nameof(IdParametro), "id")]
public class JuegoFormViewModel : BaseViewModel
{
    private readonly DatabaseService _dbService;
    private int _idJuego;
    private string _titulo = "Nuevo videojuego";
    private string _nombre = string.Empty;
    private Plataforma? _plataformaSeleccionada;
    private Genero? _generoSeleccionado;
    private string? _estadoSeleccionado;

    public string IdParametro
    {
        get => _idJuego.ToString();
        set => int.TryParse(value, out _idJuego);
    }

    public string Titulo
    {
        get => _titulo;
        set => SetProperty(ref _titulo, value);
    }

    public string Nombre
    {
        get => _nombre;
        set => SetProperty(ref _nombre, value);
    }

    public ObservableCollection<Plataforma> Plataformas { get; } = new();
    public ObservableCollection<Genero> Generos { get; } = new();
    public string[] Estados => Juego.Estados;

    public Plataforma? PlataformaSeleccionada
    {
        get => _plataformaSeleccionada;
        set => SetProperty(ref _plataformaSeleccionada, value);
    }

    public Genero? GeneroSeleccionado
    {
        get => _generoSeleccionado;
        set => SetProperty(ref _generoSeleccionado, value);
    }

    public string? EstadoSeleccionado
    {
        get => _estadoSeleccionado;
        set => SetProperty(ref _estadoSeleccionado, value);
    }

    public ICommand GuardarCommand { get; }
    public ICommand CancelarCommand { get; }

    public JuegoFormViewModel(DatabaseService dbService)
    {
        _dbService = dbService;
        GuardarCommand = new Command(async () => await GuardarAsync());
        CancelarCommand = new Command(async () => await CancelarAsync());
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
            var plataformas = await _dbService.ObtenerPlataformasAsync();
            Plataformas.Clear();

            foreach (var p in plataformas)
            {
                Plataformas.Add(p);
            }

            var generos = await _dbService.ObtenerGenerosAsync();
            Generos.Clear();

            foreach (var g in generos)
            {
                Generos.Add(g);
            }

            if (_idJuego == 0)
            {
                Titulo = "Nuevo videojuego";
                return;
            }

            Titulo = "Editar videojuego";
            var juego = await _dbService.ObtenerJuegoAsync(_idJuego);

            if (juego == null)
            {
                await Shell.Current.DisplayAlertAsync("Error", "El videojuego ya no existe.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            Nombre = juego.Nombre;
            PlataformaSeleccionada = Plataformas.FirstOrDefault(p => p.IdPlataforma == juego.IdPlataforma);
            GeneroSeleccionado = Generos.FirstOrDefault(g => g.IdGenero == juego.IdGenero);
            EstadoSeleccionado = juego.Estado;
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Error al cargar el formulario: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task GuardarAsync()
    {
        if (IsBusy)
        {
            return;
        }

        string nombre = Nombre.Trim();

        if (nombre.Length == 0)
        {
            await Shell.Current.DisplayAlertAsync("Validación", "Ingresa el nombre del videojuego.", "OK");
            return;
        }

        if (PlataformaSeleccionada == null)
        {
            await Shell.Current.DisplayAlertAsync("Validación", "Selecciona una plataforma.", "OK");
            return;
        }

        if (GeneroSeleccionado == null)
        {
            await Shell.Current.DisplayAlertAsync("Validación", "Selecciona un género.", "OK");
            return;
        }

        if (string.IsNullOrEmpty(EstadoSeleccionado) || !Juego.Estados.Contains(EstadoSeleccionado))
        {
            await Shell.Current.DisplayAlertAsync("Validación", "Selecciona un estado válido.", "OK");
            return;
        }

        IsBusy = true;
        try
        {
            var juego = new Juego
            {
                IdJuego = _idJuego,
                Nombre = nombre,
                Estado = EstadoSeleccionado,
                IdPlataforma = PlataformaSeleccionada.IdPlataforma,
                IdGenero = GeneroSeleccionado.IdGenero
            };

            await _dbService.GuardarJuegoAsync(juego);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Error al guardar: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task CancelarAsync()
    {
        bool confirmar = await Shell.Current.DisplayAlertAsync("Confirmar",
            "¿Deseas cancelar? Se perderán los cambios.", "Sí, cancelar", "Seguir editando");

        if (!confirmar)
        {
            return;
        }

        await Shell.Current.GoToAsync("..");
    }
}
