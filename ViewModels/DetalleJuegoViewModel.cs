using System.Collections.ObjectModel;
using System.Windows.Input;
using GameBacklog.Models;
using GameBacklog.Services;
using GameBacklog.Views;

namespace GameBacklog.ViewModels;

[QueryProperty(nameof(IdParametro), "id")]
public class DetalleJuegoViewModel : BaseViewModel
{
    private readonly DatabaseService _dbService;
    private int _idJuego;
    private int _idSesionEnEdicion;
    private Juego? _juegoActual;
    private DateTime _fechaSesion = DateTime.Today;
    private string _comentarioSesion = string.Empty;
    private bool _editandoSesion;
    private bool _noHaySesiones;

    public string IdParametro
    {
        get => _idJuego.ToString();
        set => int.TryParse(value, out _idJuego);
    }

    public Juego? JuegoActual
    {
        get => _juegoActual;
        set => SetProperty(ref _juegoActual, value);
    }

    public ObservableCollection<SesionJuego> Sesiones { get; } = new();

    public bool NoHaySesiones
    {
        get => _noHaySesiones;
        set => SetProperty(ref _noHaySesiones, value);
    }

    public DateTime FechaSesion
    {
        get => _fechaSesion;
        set => SetProperty(ref _fechaSesion, value);
    }

    public string ComentarioSesion
    {
        get => _comentarioSesion;
        set => SetProperty(ref _comentarioSesion, value);
    }

    public bool EditandoSesion
    {
        get => _editandoSesion;
        set
        {
            if (SetProperty(ref _editandoSesion, value))
            {
                OnPropertyChanged(nameof(TextoBotonSesion));
            }
        }
    }

    public string TextoBotonSesion => EditandoSesion ? "Actualizar sesión" : "Agregar sesión";

    public ICommand EditarJuegoCommand { get; }
    public ICommand EliminarJuegoCommand { get; }
    public ICommand GuardarSesionCommand { get; }
    public ICommand EditarSesionCommand { get; }
    public ICommand EliminarSesionCommand { get; }
    public ICommand CancelarEdicionSesionCommand { get; }

    public DetalleJuegoViewModel(DatabaseService dbService)
    {
        _dbService = dbService;
        EditarJuegoCommand = new Command(async () => await Shell.Current.GoToAsync($"{nameof(JuegoFormPage)}?id={_idJuego}"));
        EliminarJuegoCommand = new Command(async () => await EliminarJuegoAsync());
        GuardarSesionCommand = new Command(async () => await GuardarSesionAsync());
        EditarSesionCommand = new Command<SesionJuego>((s) => IniciarEdicionSesion(s));
        EliminarSesionCommand = new Command<SesionJuego>(async (s) => await EliminarSesionAsync(s));
        CancelarEdicionSesionCommand = new Command(async () => await CancelarEdicionSesionAsync());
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
            var juego = await _dbService.ObtenerJuegoAsync(_idJuego);

            if (juego == null)
            {
                await Shell.Current.DisplayAlertAsync("Error", "El videojuego ya no existe.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            JuegoActual = juego;
            await CargarSesionesAsync();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Error al cargar el detalle: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task CargarSesionesAsync()
    {
        var sesiones = await _dbService.ObtenerSesionesAsync(_idJuego);
        Sesiones.Clear();
        foreach (var sesion in sesiones)
        {
            Sesiones.Add(sesion);
        }

        NoHaySesiones = Sesiones.Count == 0;
    }

    private async Task EliminarJuegoAsync()
    {
        if (JuegoActual == null || IsBusy)
        {
            return;
        }

        bool confirmar = await Shell.Current.DisplayAlertAsync("Confirmar",
            $"¿Deseas eliminar '{JuegoActual.Nombre}' y sus {Sesiones.Count} sesión(es)?",
            "Sí, Eliminar", "Cancelar");

        if (!confirmar)
        {
            return;
        }

        IsBusy = true;
        try
        {
            await _dbService.EliminarJuegoAsync(JuegoActual);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Error al eliminar: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task GuardarSesionAsync()
    {
        if (IsBusy)
        {
            return;
        }

        string comentario = ComentarioSesion.Trim();

        if (comentario.Length == 0)
        {
            await Shell.Current.DisplayAlertAsync("Validación", "Escribe un comentario para la sesión.", "OK");
            return;
        }
        if (FechaSesion.Date > DateTime.Today)
        {
            await Shell.Current.DisplayAlertAsync("Validación", "La fecha de la sesión no puede ser futura.", "OK");
            return;
        }

        IsBusy = true;
        try
        {
            var sesion = new SesionJuego
            {
                IdSesion = _idSesionEnEdicion,
                IdJuego = _idJuego,
                Fecha = FechaSesion.Date,
                Comentario = comentario
            };

            await _dbService.GuardarSesionAsync(sesion);
            LimpiarFormularioSesion();
            await CargarSesionesAsync();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Error al guardar la sesión: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void IniciarEdicionSesion(SesionJuego sesion)
    {
        if (sesion == null)
        {
            return;
        }

        _idSesionEnEdicion = sesion.IdSesion;
        FechaSesion = sesion.Fecha;
        ComentarioSesion = sesion.Comentario;
        EditandoSesion = true;
    }

    private async Task CancelarEdicionSesionAsync()
    {
        bool confirmar = await Shell.Current.DisplayAlertAsync("Confirmar",
            "¿Deseas cancelar la edición? Se perderán los cambios de la sesión.",
            "Sí, cancelar", "Seguir editando");

        if (!confirmar)
        {
            return;
        }

        LimpiarFormularioSesion();
    }

    private async Task EliminarSesionAsync(SesionJuego sesion)
    {
        if (sesion == null || IsBusy)
        {
            return;
        }

        bool confirmar = await Shell.Current.DisplayAlertAsync("Confirmar",
            "¿Deseas eliminar esta sesión?", "Sí, Eliminar", "Cancelar");

        if (!confirmar)
        {
            return;
        }

        IsBusy = true;
        try
        {
            await _dbService.EliminarSesionAsync(sesion);

            if (sesion.IdSesion == _idSesionEnEdicion)
            {
                LimpiarFormularioSesion();
            }

            await CargarSesionesAsync();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Error al eliminar la sesión: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void LimpiarFormularioSesion()
    {
        _idSesionEnEdicion = 0;
        FechaSesion = DateTime.Today;
        ComentarioSesion = string.Empty;
        EditandoSesion = false;
    }
}
